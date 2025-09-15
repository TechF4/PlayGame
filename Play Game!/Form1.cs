//Adding C# Libraries

using System.Windows.Forms;
using System.Threading;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace Play_Game_
{
    public partial class formOne : Form
    {
        public formOne()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {   
            // Changing the visibilty of the buttons and label
            startButton.Visible = false;
            instructionsButton.Visible = false;
            countdownLabel.Visible = true;

            // Added the sound
            SoundPlayer countdown = new SoundPlayer("Resources/countdown.wav");
            countdown.Play();

            // Starts the countdown
            countdownLabel.Text = "Game will start in: 3";

            
            // Stops for 1 second 
            Refresh();
            Thread.Sleep(1000);

            countdownLabel.Text = "Game will start in: 2";

            Refresh();
            Thread.Sleep(1000);

            countdownLabel.Text = "Game will start in: 1";

            Refresh();
            Thread.Sleep(1000);

            
            countdownLabel.Text = "Go!";

            //Starts the go sound
            SoundPlayer go = new SoundPlayer("Resources/go.wav");
            go.Play();

            // Changes the background colors to green
            countdownLabel.BackColor = Color.Yellow;
            this.BackColor = Color.Yellow;

        }

        private void countdownLabel_Click(object sender, EventArgs e)
        {



        }

        private void instructionsButton_Click(object sender, EventArgs e)
        {   
            //Makes the countdownLabel visible and shows the instuctions
            countdownLabel.Visible = true;
            countdownLabel.Text = "Welcome to (Game Name)";

            // Pauses for 1 second
            Refresh();
            Thread.Sleep(1500);

            countdownLabel.Text = "Use the arrow keys to move your character. You can click buttons. Click Start Game to begin.";
        }
    }
}
