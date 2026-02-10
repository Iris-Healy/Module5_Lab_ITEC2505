using Module5Lab;

// Instantiate player
Player player = new Player("Iris", 1);
// Test add points method
player.AddPoints(100);
// Test get score and get lives left methods
Console.WriteLine("Welcome to the game! Your score is: " + player.GetScore() + " You have " + player.GetLivesLeft() + " lives left!");
// test kill method
player.Kill();
// Test if kill method works
Console.WriteLine("An orc attacks you. Sorry, you were killed. You have " + player.GetLivesLeft() + " lives left!");

SuperPlayer superIris = new SuperPlayer();
superIris.AddPoints(200);
superIris.Fly();

Console.WriteLine($"SuperPlayer score: {superIris.GetScore()}), Lives left: {superIris.GetLivesLeft()}");