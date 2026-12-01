using System;
using System.Collections.Generic;
using System.Text;

namespace TwitterClone.Domain.Entities
{
    public class Retweet : BaseEntity
    {
        private Guid _tweetId;
        private Guid _userId;
        private string? _comment; // for sharing with a caption

        public Retweet( ) : base(Guid.NewGuid()) // constructor
        { 
 
        }

        // properties
        public Guid TweetId { get { return _tweetId; } set { _tweetId = value; } }
        public Guid UserId { get { return _userId; } set { _userId = value; } }
        public string? Comment { get { return _comment; } set { _comment = value; } }
    }
}
