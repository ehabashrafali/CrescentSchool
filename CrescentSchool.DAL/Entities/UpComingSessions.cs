using CrescentSchool.Models.Enums;

namespace CrescentSchool.DAL.Entities;

public class UpComingSessions
{
    public Guid Id { get; set; }
    public DateTime SessionDateTime { get; set; }
    public string ZoomMeeting { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public Guid StudentId { get; set; }
    public Guid InstructorId { get; set; }
    public DateTime? FirstJoinedAt { get; set; }
    public DateTime? LastLeftAt { get; set; }
    public SessionDuration TotalDuration { get; set; }
    public long ZoomMeetingId { get; set; }
    public string ZoomMeetingUuid { get; set; }
    public string ZoomJoinUrl { get; set; }
    public bool IsJoined { get; set; }
    public StudentAttendanceStatus? Canceled { get; set; } = null;
    public bool IsPendingRescheduled { get; set; } = false;
    public bool IsCompentasion { get; set; } = false;
}
