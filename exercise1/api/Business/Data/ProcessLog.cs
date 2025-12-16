using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace StargateAPI.Business.Data;

[Table("ProcessLog")]
public class ProcessLog
{
    public long Id { get; set; }

    public DateTimeOffset TimestampUtc { get; set; } = DateTimeOffset.UtcNow;
    
    public string TraceId { get; set; } = string.Empty;
    
    public string RequestName { get; set; } = string.Empty;
    public string Outcome { get; set; } = "Success";
    public int? ResponseCode { get; set; }           // optional: your BaseResponse.ResponseCode
    public bool? Success { get; set; }               // optional: your BaseResponse.Success
    
    public string? Message { get; set; }
    public string? ExceptionType { get; set; }
    public string? ExceptionMessage { get; set; }
    public string? ExceptionStackTrace { get; set; }
    
    public int DurationMs { get; set; }
    
    public string? RequestJson { get; set; }
}

public class ProcessLogConfiguration : IEntityTypeConfiguration<ProcessLog>
{
    public void Configure(EntityTypeBuilder<ProcessLog> b)
    {
        b.HasKey(x => x.Id);

        b.Property(x => x.TimestampUtc).IsRequired();
        b.Property(x => x.TraceId).IsRequired().HasMaxLength(64);
        b.Property(x => x.RequestName).IsRequired().HasMaxLength(200);
        b.Property(x => x.Outcome).IsRequired().HasMaxLength(20);

        b.Property(x => x.Message).HasMaxLength(2000);
        b.Property(x => x.ExceptionType).HasMaxLength(300);
        b.Property(x => x.ExceptionMessage).HasMaxLength(4000);

        b.HasIndex(x => x.TimestampUtc);
        b.HasIndex(x => x.TraceId);
        b.HasIndex(x => new { x.RequestName, x.TimestampUtc });
    }
}
