using System;
using System.Collections.Generic;
using System.Text;

namespace TwitterClone.Domain.Entities
{
    public class User : BaseEntity, IFollowable, INotifiable
    {
        public User() : base(Guid.NewGuid()) // constructor
        {

        }
        private string _firstName;
        private string _lasttName;
        private string _email;
        private string? _phoneNumber;
        private string _passwordHash;
        private List<Guid> _following = new List<Guid>();
        private List<Notification> _unreadNotifications = new List<Notification>();


        // properties

        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value; }
        }
        public string LastName
        {
            get { return _lasttName; }
            set { _lasttName = value; }
        }
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }
        public string? PhoneNumber
        {
            get { return _phoneNumber; }
            set { _phoneNumber = value; }
        }
        public string PasswordHash
        {
            get { return _passwordHash; }
            set { _passwordHash = value; }
        }
        public string Username { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; } = string.Empty;

        // navigation properties (for database relationships)
        public List<UserRole> UserRoles { get; set; } = new List<UserRole>();

        // interface contracts

        public void Follow(Guid userId)
        {
            if( !_following.Contains(userId) )
            {
                _following.Add(userId);
            }
        }

        public void UnFollow(Guid userId)
        {
            if( _following.Contains(userId) )
            {
                _following.Remove(userId);
            }
        }

        public void AddNotification(Notification notification)
        {
            if( !_unreadNotifications.Contains(notification)  )
            {
                _unreadNotifications.Add(notification);
            }
        }

        public void ReadNotification(Notification notification)
        {
            if( _unreadNotifications.Contains(notification) )
            {
                _unreadNotifications.Remove(notification);
            }
        }
    }
}
