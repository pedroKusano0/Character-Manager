public class Program
{
    static void Main()
    {
        Game game = new Game();
        Menu menu = new Menu(game);

        menu.DisplayMenu();
    }
}