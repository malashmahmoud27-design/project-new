namespace project
{
    public enum MobileCondition
    {
        New,
        Used
    }

    public class Mobile
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Brand { get; set; }
        public string Price { get; set; }
        public MobileCondition Condition { get; set; }
    }
}