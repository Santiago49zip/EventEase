using EventEase.Models;

namespace EventEase.Services
{
    public class AttendanceService
    {
        private readonly List<AttendanceRecord> _records = [];

        public bool RegisterAttendance(AttendanceRecord record)
        {
            bool alreadyRegistered = _records.Any(r =>
                r.Email == record.Email &&
                r.EventId == record.EventId);

            if (alreadyRegistered)
            {
                return false;
            }

            _records.Add(record);

            return true;
        }

        public List<AttendanceRecord> GetAttendanceByEvent(int eventId)
        {
            return _records
                .Where(r => r.EventId == eventId)
                .ToList();
        }

        public int GetAttendanceCount(int eventId)
        {
            return _records.Count(r => r.EventId == eventId);
        }
    }
}