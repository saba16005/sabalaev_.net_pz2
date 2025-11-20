namespace EPLPlayersApp.Tables 
{
    public class Position // Клас позиції з його інформацією
    {
        public int Id { get; set; } 
        public string Name { get; set; } 
        public List<Player> Players { get; set; } = new List<Player>(); // Список для реалізації зв'язку
    }
}