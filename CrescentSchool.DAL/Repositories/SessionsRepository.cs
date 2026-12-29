using CrescentSchool.Core.Extensions;
using CrescentSchool.DAL.DbContext;
using CrescentSchool.DAL.Dtos;
using CrescentSchool.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrescentSchool.DAL.Repositories;

public class SessionsRepository(ApplicationDbContext context) : ISessionsRepository
{
    public Task<List<UpComingSessions>> GetLiveSessionsAsync(
        DateTime utcNow,
        CancellationToken cancellationToken
    )
    {
        var earliestStart = utcNow.AddMinutes(-5);
        var latestStart = utcNow.AddMinutes(30);

        return context
            .UpCommingSessions.AsNoTracking()
            .Where(session =>
                session.SessionDateTime >= earliestStart
                && session.SessionDateTime <= latestStart
                && session.Canceled == null
                && !session.IsPendingRescheduled
            )
            .OrderBy(session => session.SessionDateTime)
            .ThenBy(session => session.InstructorName)
            .ToListAsync(cancellationToken);
    }

    public async Task<Guid?> CreateSession(
        CreateSessionDto sessionDto,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var session = new Session(
                sessionDto.Date.Kind == DateTimeKind.Unspecified
                    ? DateTime.SpecifyKind(sessionDto.Date, DateTimeKind.Utc)
                    : sessionDto.Date.ToUniversalTime(),
                sessionDto.StudentId,
                sessionDto.InstructorId,
                sessionDto.StudentSessionStatus,
                sessionDto.InstructorSessionStatus,
                sessionDto.Duration
            );
            await context.Sessions.AddAsync(session, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            return session.Id;
        }
        catch (Exception)
        {
            throw new Exception("An error occurred while saving the entity changes");
        }
    }

    public async Task CreateUpComingSessions(
        List<TimeTableSessionDto> upcomingSessions,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var upComingSessions = upcomingSessions.Select(s => new UpComingSessions
            {
                ZoomMeetingId = s.ZoomMeetingId,
                ZoomMeetingUuid = s.Uuid,
                ZoomJoinUrl = s.ZoomMeeting,
                StudentId = s.StudentId,
                InstructorId = s.InstructorId,
                InstructorName = s.InstructorName,
                StudentName = s.StudentName,
                ZoomMeeting = s.ZoomMeeting,
                TotalDuration = s.Duration,
                IsCompentasion = s.IsCompentasion,
                SessionDateTime =
                    s.SessionDateTime.Kind == DateTimeKind.Utc
                        ? s.SessionDateTime
                        : s.SessionDateTime.ToUniversalTime(),
            });
            await context.UpCommingSessions.AddRangeAsync(upComingSessions, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            throw new Exception("An Error occurred while saving upcoming sessions", ex);
        }
    }

    public async Task DeleteSessionAsync(Guid sessionId, CancellationToken cancellation)
    {
        var session = await context.Sessions.FindAsync([sessionId], cancellation);
        if (session is null)
            throw new NotFoundException("Session", sessionId);

        context.Sessions.Remove(session);
        await context.SaveChangesAsync(cancellation);
    }

    public Task<List<UpComingSessions>> GetInstructorUpComingSessions(
        Guid instructorId,
        CancellationToken cancellationToken
    )
    {
        return context
            .UpCommingSessions.Where(s => s.InstructorId == instructorId)
            .OrderBy(s => s.SessionDateTime)
            .ToListAsync(cancellationToken);
    }

    public Task<Session?> GetSessionByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return context
            .Sessions.Include(s => s.Instructor)
                .ThenInclude(i => i.User)
            .Include(s => s.Student)
                .ThenInclude(s => s.User)
            .FirstOrDefaultAsync(session => session.Id == id, cancellationToken);
    }

    public async Task<UpComingSessions?> GetSessionByMeetingIdAsync(
        long meetingId,
        CancellationToken cancellationToken
    )
    {
        return await context.UpCommingSessions.FirstOrDefaultAsync(
            session => session.ZoomMeetingId == meetingId,
            cancellationToken
        );
    }

    public async Task<(List<Session>, int)> GetSessionsAsync(
        int? pageNumber,
        int? pageSize,
        CancellationToken cancellationToken
    )
    {
        IQueryable<Session> query = context
            .Sessions.AsNoTracking()
            .Include(s => s.Instructor)
                .ThenInclude(i => i.User)
            .Include(s => s.Student)
                .ThenInclude(st => st.User)
            .OrderByDescending(s => s.Date);
        var totalCount = await query.CountAsync(cancellationToken);

        if (pageNumber.HasValue && pageSize.HasValue && pageNumber > 0 && pageSize > 0)
        {
            var skip = (pageNumber.Value - 1) * pageSize.Value;
            query = query.Skip(skip).Take(pageSize.Value);
        }

        return (await query.ToListAsync(cancellationToken), totalCount);
    }

    public async Task<List<Session>> GetSessionsByInstructorIdAndDateAsync(
        Guid id,
        DateTimeOffset date,
        CancellationToken cancellationToken
    )
    {
        var month = date.Month;
        var year = date.Year;
        return await context
            .Sessions.Include(s => s.Instructor)
                .ThenInclude(i => i.User)
            .Include(s => s.Student)
                .ThenInclude(s => s.User)
            .Where(s => s.Instructor.Id == id && s.Date.Month == month && s.Date.Year == year)
            .ToListAsync(cancellationToken);
    }

    public Task<List<Session>> GetSessionsByInstructorIdAsync(
        Guid instructorId,
        CancellationToken cancellationToken
    ) =>
        context
            .Sessions.Where(s => s.InstructorId == instructorId)
            .Include(s => s.Instructor)
                .ThenInclude(i => i.User)
            .Include(s => s.Student)
                .ThenInclude(s => s.User)
            .ToListAsync(cancellationToken);

    public async Task<List<Session>> GetSessionsByStudentIdAndDateAsync(
        Guid studentId,
        DateTimeOffset date,
        CancellationToken cancellationToken
    )
    {
        var month = date.Month;
        var year = date.Year;
        return await context
            .Sessions.Include(s => s.Instructor)
                .ThenInclude(i => i.User)
            .Include(s => s.Student)
                .ThenInclude(s => s.User)
            .Where(s => s.Student.Id == studentId && s.Date.Month == month && s.Date.Year == year)
            .ToListAsync(cancellationToken);
    }

    public Task<List<Session>> GetSessionsByStudentIdAsync(
        Guid studentId,
        CancellationToken cancellationToken = default
    ) =>
        context
            .Sessions.Where(s => s.Student.Id == studentId)
            .Include(s => s.Instructor)
                .ThenInclude(i => i.User)
            .Include(s => s.Student)
                .ThenInclude(s => s.User)
            .ToListAsync(cancellationToken);

    public async Task<List<UpComingSessions>> GetStudentUpComingSessions(
        Guid studentId,
        CancellationToken cancellationToken
    ) =>
        await context
            .UpCommingSessions.Where(s => s.StudentId == studentId)
            .OrderBy(s => s.SessionDateTime)
            .ToListAsync(cancellationToken);

    public async Task<List<UpComingSessions>> GetUpComingSessionsToSettleAsync(
        DateTime utcNow,
        CancellationToken cancellationToken
    )
    {
        var today = utcNow.Date;
        var yesterday = today.AddDays(-1);

        return await context
            .UpCommingSessions.Where(s =>
                s.SessionDateTime >= yesterday
                && s.SessionDateTime < today
                && s.IsPendingRescheduled == false
                && s.IsCompentasion == false
            )
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateSession(Session session, CancellationToken cancellationToken)
    {
        context.Update(session);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateUpComingSessions(
        UpComingSessions session,
        CancellationToken cancellationToken
    )
    {
        context.Update(session);
        return context.SaveChangesAsync(cancellationToken);
    }

    public async Task AddSessions(List<Session> sessions, CancellationToken cancellationToken)
    {
        await context.Sessions.AddRangeAsync(sessions, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpComingSessionExistsAsync(
        Guid instructorId,
        Guid studentId,
        DateTime sessionDateTime,
        CancellationToken cancellationToken
    ) =>
        await context.UpCommingSessions.AnyAsync(
            session =>
                session.InstructorId == instructorId
                && session.StudentId == studentId
                && session.SessionDateTime == sessionDateTime,
            cancellationToken
        );

    public async Task<UpComingSessions> GetUpComingSessionByIdAsync(
        long meetingId,
        CancellationToken cancellationToken
    )
    {
        var session = await context.UpCommingSessions.FirstOrDefaultAsync(
            s => s.ZoomMeetingId == meetingId,
            cancellationToken
        );
        if (session is null)
            throw new NotFoundException($"session with meeting Id {meetingId} not found.");
        return session;
    }
}
