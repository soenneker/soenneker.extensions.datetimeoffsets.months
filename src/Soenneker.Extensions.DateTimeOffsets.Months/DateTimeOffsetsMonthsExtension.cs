using System;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace Soenneker.Extensions.DateTimeOffsets.Months;

/// <summary>
/// Provides extension methods for <see cref="DateTimeOffset"/> that operate on month boundaries,
/// including helpers that compute month starts/ends in a specified time zone while returning UTC instants.
/// </summary>
public static class DateTimeOffsetsMonthsExtension
{
    private const long _oneTick = 1;

    /// <summary>
    /// Returns the start of the month containing <paramref name="dateTimeOffset"/>.
    /// </summary>
    /// <remarks>No time zone conversion is performed and the offset is preserved.</remarks>
    /// <returns>The start of the month containing <paramref name="dateTimeOffset"/>.</returns>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset ToStartOfMonth(this DateTimeOffset dateTimeOffset)
    {
        DateTime date = dateTimeOffset.Date;
        long ticks = date.Ticks - (date.Day - 1) * TimeSpan.TicksPerDay;
        return new DateTimeOffset(ticks, dateTimeOffset.Offset);
    }

    /// <summary>
    /// Returns the end of the month containing <paramref name="dateTimeOffset"/>.
    /// </summary>
    /// <remarks>
    /// Computed as one tick before the start of the next month. No time zone conversion is performed and the offset is preserved.
    /// </remarks>
    /// <returns>The end of the month containing <paramref name="dateTimeOffset"/>.</returns>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset ToEndOfMonth(this DateTimeOffset dateTimeOffset)
        => ShiftMonthStart(dateTimeOffset, 1).AddTicks(-_oneTick);

    /// <summary>
    /// Returns the start of the next month relative to <paramref name="dateTimeOffset"/>.
    /// </summary>
    /// <returns>The start of the next month relative to <paramref name="dateTimeOffset"/>.</returns>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset ToStartOfNextMonth(this DateTimeOffset dateTimeOffset)
        => ShiftMonthStart(dateTimeOffset, 1);

    /// <summary>
    /// Returns the start of the previous month relative to <paramref name="dateTimeOffset"/>.
    /// </summary>
    /// <returns>The start of the previous month relative to <paramref name="dateTimeOffset"/>.</returns>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset ToStartOfPreviousMonth(this DateTimeOffset dateTimeOffset)
        => ShiftMonthStart(dateTimeOffset, -1);

    /// <summary>
    /// Returns the end of the previous month relative to <paramref name="dateTimeOffset"/>.
    /// </summary>
    /// <remarks>
    /// Computed as one tick before the start of the current month. No time zone conversion is performed and the offset is preserved.
    /// </remarks>
    /// <returns>The end of the previous month relative to <paramref name="dateTimeOffset"/>.</returns>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset ToEndOfPreviousMonth(this DateTimeOffset dateTimeOffset)
        => dateTimeOffset.ToStartOfMonth().AddTicks(-_oneTick);

    /// <summary>
    /// Returns the end of the next month relative to <paramref name="dateTimeOffset"/>.
    /// </summary>
    /// <remarks>
    /// Computed as one tick before the start of the month after next. No time zone conversion is performed and the offset is preserved.
    /// </remarks>
    /// <returns>The end of the next month relative to <paramref name="dateTimeOffset"/>.</returns>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset ToEndOfNextMonth(this DateTimeOffset dateTimeOffset)
        => ShiftMonthStart(dateTimeOffset, 2).AddTicks(-_oneTick);

    /// <summary>
    /// Computes the start of the month in <paramref name="tz"/> that contains the instant <paramref name="utcInstant"/>,
    /// returning the result as a UTC <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <remarks>
    /// This computes the boundary as a local wall time (00:00 on the 1st) and maps it to UTC using the time zone's rules
    /// at that wall time (DST-safe).
    /// </remarks>
    /// <returns>Computes the start of the month in <paramref name="tz"/> that contains the instant <paramref name="utcInstant"/>, returning the result as a UTC <see cref="DateTimeOffset"/>.</returns>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset ToStartOfTzMonth(this DateTimeOffset utcInstant, TimeZoneInfo tz)
        => ToStartOfTzMonthAtOffset(utcInstant, tz, 0);

    /// <summary>
    /// Computes the end of the month in <paramref name="tz"/> that contains the instant <paramref name="utcInstant"/>,
    /// returning the result as a UTC <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <remarks>Computed as one tick before the start of the next month in <paramref name="tz"/> (DST-safe).</remarks>
    /// <returns>Computes the end of the month in <paramref name="tz"/> that contains the instant <paramref name="utcInstant"/>, returning the result as a UTC <see cref="DateTimeOffset"/>.</returns>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset ToEndOfTzMonth(this DateTimeOffset utcInstant, TimeZoneInfo tz)
        => ToStartOfTzMonthAtOffset(utcInstant, tz, 1).AddTicks(-_oneTick);

    /// <summary>
    /// Computes the start of the previous month in <paramref name="tz"/> relative to the instant <paramref name="utcInstant"/>,
    /// returning the result as a UTC <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <returns>Computes the start of the previous month in <paramref name="tz"/> relative to the instant <paramref name="utcInstant"/>, returning the result as a UTC <see cref="DateTimeOffset"/>.</returns>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset ToStartOfPreviousTzMonth(this DateTimeOffset utcInstant, TimeZoneInfo tz)
        => ToStartOfTzMonthAtOffset(utcInstant, tz, -1);

    /// <summary>
    /// Computes the end of the previous month in <paramref name="tz"/> relative to the instant <paramref name="utcInstant"/>,
    /// returning the result as a UTC <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <remarks>Computed as one tick before the start of the current month in <paramref name="tz"/> (DST-safe).</remarks>
    /// <returns>Computes the end of the previous month in <paramref name="tz"/> relative to the instant <paramref name="utcInstant"/>, returning the result as a UTC <see cref="DateTimeOffset"/>.</returns>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset ToEndOfPreviousTzMonth(this DateTimeOffset utcInstant, TimeZoneInfo tz)
        => ToStartOfTzMonthAtOffset(utcInstant, tz, 0).AddTicks(-_oneTick);

    /// <summary>
    /// Computes the start of the next month in <paramref name="tz"/> relative to the instant <paramref name="utcInstant"/>,
    /// returning the result as a UTC <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <returns>Computes the start of the next month in <paramref name="tz"/> relative to the instant <paramref name="utcInstant"/>, returning the result as a UTC <see cref="DateTimeOffset"/>.</returns>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset ToStartOfNextTzMonth(this DateTimeOffset utcInstant, TimeZoneInfo tz)
        => ToStartOfTzMonthAtOffset(utcInstant, tz, 1);

    /// <summary>
    /// Computes the end of the next month in <paramref name="tz"/> relative to the instant <paramref name="utcInstant"/>,
    /// returning the result as a UTC <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <remarks>Computed as one tick before the start of the month after next in <paramref name="tz"/> (DST-safe).</remarks>
    /// <returns>Computes the end of the next month in <paramref name="tz"/> relative to the instant <paramref name="utcInstant"/>, returning the result as a UTC <see cref="DateTimeOffset"/>.</returns>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset ToEndOfNextTzMonth(this DateTimeOffset utcInstant, TimeZoneInfo tz)
        => ToStartOfTzMonthAtOffset(utcInstant, tz, 2).AddTicks(-_oneTick);

    /// <summary>
    /// Returns the start of the month that is <paramref name="monthOffset"/> months from the month containing
    /// <paramref name="utcInstant"/> in <paramref name="tz"/>, as a UTC instant. Used for DST-correct TZ boundaries.
    /// </summary>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static DateTimeOffset ToStartOfTzMonthAtOffset(this DateTimeOffset utcInstant, TimeZoneInfo tz, int monthOffset)
    {
        if (ReferenceEquals(tz, TimeZoneInfo.Utc))
        {
            DateTimeOffset utc = utcInstant.ToUniversalTime();
            return monthOffset == 0 ? utc.ToStartOfMonth() : ShiftMonthStart(utc, monthOffset);
        }

        DateTime local = TimeZoneInfo.ConvertTimeFromUtc(utcInstant.UtcDateTime, tz);

        // Month boundary as *local* wall time (00:00 on the 1st), then offset months.
        DateTime localStart = new(local.Year, local.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);
        if (monthOffset != 0)
            localStart = localStart.AddMonths(monthOffset);

        ref var cache = ref _lastBoundary;
        bool sameZone = ReferenceEquals(cache.Zone, tz);
        if (sameZone)
        {
            if (cache.Local == localStart)
                return cache.Utc;
            if (cache.PreviousLocal == localStart)
                return cache.PreviousUtc;
        }

        DateTimeOffset resolved = ResolveUncached(localStart, tz);
        if (sameZone)
        {
            cache.PreviousLocal = cache.Local;
            cache.PreviousUtc = cache.Utc;
        }
        else
        {
            cache.Zone = tz;
            cache.PreviousLocal = localStart;
            cache.PreviousUtc = resolved;
        }

        cache.Local = localStart;
        cache.Utc = resolved;
        return resolved;
    }

    // Keep both ends of a range on this thread. Changing zones replaces both entries.
    [System.ThreadStatic]
    private static (TimeZoneInfo? Zone, DateTime Local, DateTimeOffset Utc, DateTime PreviousLocal, DateTimeOffset PreviousUtc) _lastBoundary;

    private static DateTimeOffset ResolveUncached(DateTime localStart, TimeZoneInfo tz)
    {
        // Some historical time-zone transitions skipped local midnight. In that case, the
        // first representable instant in the month is the first valid local minute.
        while (tz.IsInvalidTime(localStart))
            localStart = localStart.AddMinutes(1);

        DateTime utcStart;

        if (tz.IsAmbiguousTime(localStart))
        {
            TimeSpan[] offsets = tz.GetAmbiguousTimeOffsets(localStart);
            TimeSpan earlierOffset = offsets[0] >= offsets[1] ? offsets[0] : offsets[1];
            utcStart = DateTime.SpecifyKind(localStart - earlierOffset, DateTimeKind.Utc);
        }
        else
        {
            utcStart = TimeZoneInfo.ConvertTimeToUtc(localStart, tz);
        }

        return new DateTimeOffset(utcStart, TimeSpan.Zero);
    }

    private static DateTimeOffset ShiftMonthStart(DateTimeOffset dateTimeOffset, int monthOffset)
    {
        (int year, int month, _) = dateTimeOffset.DateTime;

        // Preserve the original validation order near the representable limits.
        if (year is 1 or 9999)
            return dateTimeOffset.ToStartOfMonth().AddMonths(monthOffset);

        int target = month + monthOffset;
        if (target > 12)
        {
            target -= 12;
            year++;
        }
        else if (target < 1)
        {
            target += 12;
            year--;
        }

        return new DateTimeOffset(year, target, 1, 0, 0, 0, dateTimeOffset.Offset);
    }
}
