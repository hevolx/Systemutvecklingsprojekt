using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.Extensions.DependencyInjection;

namespace WebGUI.Data
{
    /// <summary>
    /// SQL Server kan översätta TimeOnly.Hour (DATEPART), men SQLite-providern i EF Core 9
    /// kan det inte. StatisticsRepository grupperar på b.TimeSlot.Hour, så här läggs en
    /// översättning till: CAST(strftime('%H', TimeSlot) AS INTEGER). TimeOnly lagras som "HH:mm:ss".
    /// </summary>
    public sealed class TimeOnlyHourTranslator : IMemberTranslator
    {
        private static readonly MemberInfo HourMember = typeof(TimeOnly).GetProperty(nameof(TimeOnly.Hour))!;
        private static readonly MemberInfo MinuteMember = typeof(TimeOnly).GetProperty(nameof(TimeOnly.Minute))!;
        private readonly ISqlExpressionFactory _sql;

        public TimeOnlyHourTranslator(ISqlExpressionFactory sql) => _sql = sql;

        public SqlExpression? Translate(SqlExpression? instance, MemberInfo member, Type returnType, IDiagnosticsLogger<DbLoggerCategory.Query> logger)
        {
            if (instance == null) return null;
            string? format = member == HourMember ? "%H" : member == MinuteMember ? "%M" : null;
            if (format == null) return null;

            var strftime = _sql.Function("strftime", new[] { _sql.Constant(format), instance },
                nullable: true, argumentsPropagateNullability: new[] { false, true }, typeof(string));
            return _sql.Convert(strftime, typeof(int));
        }
    }

    public sealed class TimeOnlyTranslatorPlugin : IMemberTranslatorPlugin
    {
        public TimeOnlyTranslatorPlugin(ISqlExpressionFactory sql) => Translators = new[] { new TimeOnlyHourTranslator(sql) };
        public IEnumerable<IMemberTranslator> Translators { get; }
    }

    /// <summary>Registrerar översättningen i EF Core (UseSqlite(...).AddTimeOnlyTranslation()).</summary>
    public sealed class TimeOnlyTranslationExtension : IDbContextOptionsExtension
    {
        public DbContextOptionsExtensionInfo Info => new ExtensionInfo(this);
        public void ApplyServices(IServiceCollection services) => services.AddScoped<IMemberTranslatorPlugin, TimeOnlyTranslatorPlugin>();
        public void Validate(IDbContextOptions options) { }

        private sealed class ExtensionInfo : DbContextOptionsExtensionInfo
        {
            public ExtensionInfo(IDbContextOptionsExtension extension) : base(extension) { }
            public override bool IsDatabaseProvider => false;
            public override string LogFragment => "TimeOnlyTranslation ";
            public override int GetServiceProviderHashCode() => 0;
            public override bool ShouldUseSameServiceProvider(DbContextOptionsExtensionInfo other) => other is ExtensionInfo;
            public override void PopulateDebugInfo(IDictionary<string, string> debugInfo) => debugInfo["TimeOnlyTranslation"] = "1";
        }
    }
}
