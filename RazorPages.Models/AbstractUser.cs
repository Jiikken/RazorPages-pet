namespace WebApp.Models
{
    public abstract class AbstractUser
    {
        public abstract string Role { get; set; }
        public abstract int AccessLevel { get; }
        public string? PhotoPath { get; set; }

        private readonly int _id;
        private string? _login;
        private string? _firstName;
        private string? _lastName;
        private string _password;
        private string _email;

        protected AbstractUser(int id, string login, string firstName, string lastName, string password, string email)
        {
            _id = id;
            _login = login;
            _firstName = firstName;
            _lastName = lastName;
            _password = password;
            _email = email;
        }

        public virtual int GetId()
        {
            return _id;
        }

        public virtual string GetLogin()
        {
            if (_login != null)
            {
                return _login;
            }
            else
            {
                return "Ошибка! Пустая строка";
            }
        }

        public virtual void EditLogin(string login)
        {
            _login = login;
        }


        public virtual string GetFirstName()
        {
            if (_firstName != null)
            {
                return _firstName;
            }
            else
            {
                return "Ошибка! Пустая строка";
            }
        }

        public virtual void EditFirstName(string firstName)
        {
            _firstName = firstName;
        }

        public virtual string GetLastName()
        {
            if (_lastName != null)
            {
                return _lastName;
            }
            else
            {
                return "Ошибка! Пустая строка";
            }
        }

        public virtual void EditLastName(string lastName)
        {
            _lastName = lastName;
        }

        public virtual string GetPassword()
        {
            return _password;
        }

        public virtual void EditPassword(string password)
        {
            _password = password;
        }

        public virtual string GetEmail()
        {
            return _email;
        }

        public virtual void EditEmail(string email)
        {
            _email = email;
        }
    }
}
