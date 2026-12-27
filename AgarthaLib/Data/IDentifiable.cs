namespace AgarthaLib.Data
{
    /// <summary>
    ///     Indicates that this class has an ID.
    ///     Could be useful in a database.
    /// </summary>
    public interface IDentifiable
    {
        public string ID { get; }
    }
}
