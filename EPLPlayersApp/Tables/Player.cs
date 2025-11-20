namespace EPLPlayersApp.Tables 
{
    public class Player // Клас гравця з його інформацією
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public int Titles { get; set; }
        public int MarketValue { get; set; }

        // Ключі до інших таблиць
        public int PositionId { get; set; }
        public Position Position { get; set; }

        public int ClubId { get; set; }
        public Club Club { get; set; }
    }
}
