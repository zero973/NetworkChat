using System;

namespace NetworkChat.Core.Models.Users
{
    public class User
    {

        public Guid Id { get; set; }

        public string NickName { get; set; }

        public DateTime? RegistrationDate { get; set; }

        public User() { }

        public User(string nickName)
        {
            Id = Guid.NewGuid();
            NickName = nickName;
            RegistrationDate = DateTime.Now;
        }

        public override bool Equals(object obj)
        {
            return Id.Equals((obj as User).Id);
        }

        public override string ToString()
        {
            return $"{NickName} {Id}";
        }

    }
}