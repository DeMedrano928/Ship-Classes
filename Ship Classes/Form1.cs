namespace Ship_Classes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            // Creates an array of different ship objects
            Ship[] ships = {
                new Ship("Moby Dick", "1850"),
                new CruiseShip("Sea's Voyage","2002",500),
                new CargoShip("Ol\' Reliable","1927",102320)
            };

            // Loops through each ship object and displays each ship's property on text label.
            for (int i = 0; i < ships.Length; i++)
            {
                resultsLabel.Text += $"{ships[i].ToString()}\n";
            }
        }
    }
}
