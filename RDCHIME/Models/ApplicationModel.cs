using System;
using System.Collections.Generic;
using System.Text;

namespace RDCHIME.Models
{
    public class ApplicationModel
    {
        public string? reference { get; set; }
        public string? uli { get; set; }
        public string? fullname { get; set; }
        public string? sex { get; set; }
        public string? application { get; set; }
        public string? ClientType { get; set; }
        public string? schoolCompany { get; set; }
        public string? submittedDate { get; set; }

        public ApplicationModel(string reference, string uli, string fullname, string sex, string application, string ClientType, string schoolCompany, string submittedDate)
        {
            this.reference = reference;
            this.uli = uli;
            this.fullname = fullname;
            this.sex = sex;
            this.application = application;
            this.ClientType = ClientType;
            this.schoolCompany = schoolCompany;
            this.submittedDate = submittedDate;

        }
    }
}
