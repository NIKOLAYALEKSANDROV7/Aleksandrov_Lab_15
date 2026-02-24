using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aleksandrov_Lab_10.UsersClasses
{
    public class InfoEmailSending
    {
        public InfoEmailSending(string smtpClientAdress,
    StringPair emailAddressFrom,
    string emailPassword,
    StringPair emailAddressTo,
    string subject,
    string body)
        {
            SmtpClientAddress = String.IsNullOrWhiteSpace(smtpClientAdress) ?
            throw new Exception("Нельзя вставлять пробелы или пустое значение!"):
            smtpClientAdress;

            EmailAddressFrom = emailAddressFrom ?? throw new ArgumentNullException(nameof(emailAddressFrom));

            EmailPassword = String.IsNullOrWhiteSpace(emailPassword) ?
            throw new Exception("Нельзя вставлять пробелы или пустое значение!"):
            emailPassword;

            EmailAddressTo = emailAddressTo ?? throw new ArgumentNullException(nameof(emailAddressTo));

            Subject = subject ?? throw new ArgumentNullException(nameof(subject));

            Body = body ?? throw new ArgumentNullException(nameof(body));
        }

        public string SmtpClientAddress { get; set; }

        public StringPair EmailAddressFrom { get; set; }

        public string EmailPassword { get; set; }

        public StringPair EmailAddressTo { get; set; }

        public string Subject { get; set; }

        public string Body { get; set; }
    }


    public class StringPair
    {
        public StringPair(string emailAddress, string name)
        {
            EmailAddress = String.IsNullOrWhiteSpace(emailAddress) ?
            throw new Exception("Нельзя вставлять пробелы или пустное значение!") :
            emailAddress;

            Name = String.IsNullOrWhiteSpace(name) ?
            throw new Exception("Нельзя вставлять пробелы или пустное значение!") :
    
            name;
        }

        public string EmailAddress { get; set; }
        public string Name { get; set; }
    }

}
