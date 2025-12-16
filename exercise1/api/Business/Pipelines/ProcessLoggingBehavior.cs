using StargateAPI.Business.Data;
using StargateAPI.Controllers;

namespace StargateAPI.Business.Pipelines;

using System.Diagnostics;
using System.Text.Json;
using MediatR;
using Microsoft.AspNetCore.Http;

public sealed class ProcessLoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly StargateContext _db;
    private readonly IHttpContextAccessor _http;

    public ProcessLoggingBehavior(StargateContext db, IHttpContextAccessor http)
    {
        _db = db;
        _http = http;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        var traceId = _http.HttpContext?.TraceIdentifier ?? Guid.NewGuid().ToString("N");
        var requestName = typeof(TRequest).Name;

        try
        {
            var response = await next();
            sw.Stop();

            await WriteLogAsync(
                request, response, traceId, requestName, sw.ElapsedMilliseconds,
                outcome: "Success",
                ex: null,
                ct: ct);

            return response;
        }
        catch (Exception ex)
        {
            sw.Stop();

            try
            {
                await WriteLogAsync(
                    request, response: default, traceId, requestName, sw.ElapsedMilliseconds,
                    outcome: "Failure",
                    ex: ex,
                    ct: ct);
            }
            catch { /* swallow */ }

            throw;
        }
    }

    private async Task WriteLogAsync(
        TRequest request,
        TResponse? response,
        string traceId,
        string requestName,
        long durationMs,
        string outcome,
        Exception? ex,
        CancellationToken ct)
    {
        int? responseCode = null;
        bool? success = null;
        string? message = null;

        if (response is BaseResponse br)
        {
            responseCode = br.ResponseCode;
            success = br.Success;
            message = br.Message;
        }

        string? requestJson = null;
        try
        {
            requestJson = JsonSerializer.Serialize(request);
        }
        catch { /* ignore serialization issues */ }

        var log = new ProcessLog
        {
            TimestampUtc = DateTimeOffset.UtcNow,
            TraceId = traceId,
            RequestName = requestName,
            Outcome = outcome,
            DurationMs = (int)Math.Min(int.MaxValue, durationMs),

            ResponseCode = responseCode,
            Success = success,
            Message = message,

            ExceptionType = ex?.GetType().FullName,
            ExceptionMessage = ex?.Message,
            ExceptionStackTrace = ex?.StackTrace,

            RequestJson = requestJson
        };

        _db.ProcessLogs.Add(log);
        await _db.SaveChangesAsync(ct);
    }
}
