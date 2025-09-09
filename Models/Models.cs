using System;
using System.Collections.Generic;

namespace CMCS.Models
{
    public class Lecturer
    {
        public int LecturerId { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";

        public ICollection<Claim>? Claims { get; set; }
    }

    public class Claim
    {
        public int ClaimId { get; set; }
        public int LecturerId { get; set; }
        public DateTime Month { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";

        public Lecturer? Lecturer { get; set; }
        public ICollection<ClaimItem>? ClaimItems { get; set; }
        public ICollection<Attachment>? Attachments { get; set; }
        public ICollection<Approval>? Approvals { get; set; }
    }

    public class ClaimItem
    {
        public int ClaimItemId { get; set; }
        public int ClaimId { get; set; }
        public string Description { get; set; } = "";
        public decimal Hours { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }

        public Claim? Claim { get; set; }
    }

    public class Attachment
    {
        public int AttachmentId { get; set; }
        public int ClaimId { get; set; }
        public string FileName { get; set; } = "";
        public string ContentType { get; set; } = "";
        public string Path { get; set; } = "";

        public Claim? Claim { get; set; }
    }

    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public int RoleId { get; set; }
        public int? LecturerId { get; set; }

        public Role? Role { get; set; }
        public Lecturer? Lecturer { get; set; }
    }

    public class Role
    {
        public int RoleId { get; set; }
        public string Name { get; set; } = "";

        public ICollection<User>? Users { get; set; }
    }

    public class Approval
    {
        public int ApprovalId { get; set; }
        public int ClaimId { get; set; }
        public int ApprovedBy { get; set; }
        public DateTime Date { get; set; }
        public string Decision { get; set; } = "";
        public string Comments { get; set; } = "";

        public Claim? Claim { get; set; }
        public User? Approver { get; set; }
    }
}
