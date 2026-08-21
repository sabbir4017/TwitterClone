namespace TwitterClone.Domain.Entities
{
    internal class Like
    {
        private Guid _userId;
        private Guid _tweetId;
        private DateTime _likedAt;

        public Guid UserId
        {
            get { return _userId; }
        }

        public Guid TweetId
        {
            get { return TweetId; }
        }

        public DateTime LikedAt
        {
            get { return LikedAt; }
        }
    }
}
