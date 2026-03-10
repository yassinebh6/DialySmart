using System;
using System.Collections.Generic;
using System.Text;
using DialySmart.Domain.Enums;

namespace DialySmart.Domain.Entities
{
    internal class Notification
    {
        public Guid Id { get; set; }
        public Guid DestinataireId { get; set; }
        public TypeNotification Type { get; set; }
        public string Titre { get; set; }
        public string Message { get; set; }
        public DateTime? DateCreation { get; set; }
        public bool EstLue { get; set; }
        public DateTime? DateLecture { get; set; }
        public Guid? EntiteRefId { get; set; }
        public string? LienAction { get; set; }
    }
}
