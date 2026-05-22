using ApplyingTriggers.Interfaces;
using ApplyingTriggers.Models;

namespace ApplyingTriggers.Services
{
    public class SMSNotifier: IFeeNotifier
    {
        private readonly AppDbContext _context;
        public SMSNotifier(AppDbContext context)
        {
            _context = context;
        }
        public string NotifyFees(int studentId)
        {
            var student = _context.Students.Find(studentId);
            if (student == null)
            {
                return $"Student with ID: {studentId} not found.";
            }

            if (student.FeePending <= 0)
            {
                return $"Student with id {studentId} has no fee pending";
            }


            return $"Sending SMS to {student.Phone}:" +
                $"Dear {student.FirstName} {student.LastName} you have pending fees " +
                $"of {student.FeePending:C}. Please pay as soon as possible";
        }

    

}
}
