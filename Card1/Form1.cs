using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Net.Http.Headers; // Enables SoundPlayer for playing audio
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace Card1
{
    public partial class Form1 : Form
    {
        int stepSize = 5;
        int b1x = 100;
        int b1y = 50;
        int presentY = 150;    //  Y position of the bottom present
        bool startDrop = false; // controls when the present drops
        bool showMessage = false;
        Font birthdayFont = new Font("Comic Sans MS", 48, FontStyle.Bold); // cool cartoony font
        int messageAlpha = 0; // for fade-in effect
        bool showCake = false;
        int cakeAlpha = 0; // fade-in strength
        SoundPlayer sound = new SoundPlayer(Properties.Resources.happybirthday);
        //flame 1
        int flame1W = 10;
        int flame1H = 15;
        //flame 2
        int flame2W = 10;
        int flame2H = 15;
        //flame 3
        int flame3W = 10;
        int flame3H = 15;

        int flame1X = 0;
        int flame1Y = 0;

        int flame2X = 0;
        int flame2Y = 0;

        int flame3X = 0;
        int flame3Y = 0; 

        Random rand = new Random();


        public Form1()
        {
            InitializeComponent();
        }



        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            //present
            Graphics g = e.Graphics;
            g.Clear(Color.Blue);
            SolidBrush drawBrush = new SolidBrush(Color.White);
            Pen drawPen = new Pen(Color.Black, 10);
            g.FillRectangle(drawBrush, 200, presentY, 200, 150);
            g.FillRectangle(drawBrush, 187, 0 + b1x, 225, 50);
            drawBrush.Color = Color.Red;
            g.FillRectangle(drawBrush, 275, presentY, 50, 150);
            g.FillRectangle(drawBrush, 225, 0 + b1x, 25, 50);
            g.FillRectangle(drawBrush, 350, 0 + b1x, 25, 50);

            //baloons
            g.FillEllipse(drawBrush, 125 - b1y, 0 + b1x, 75, 100);
            g.FillEllipse(drawBrush, 500 - b1y, 100 + b1x, 75, 100);
            drawBrush.Color = Color.Pink;
            g.FillEllipse(drawBrush, 550 - b1y, -50 + b1x, 75, 100);
            g.FillEllipse(drawBrush, 100 - b1y, 150 + b1x, 75, 100);

            //strings
            g.DrawArc(drawPen, 110 - b1y, 75 + b1x, 50, 50, 0, 90);
            g.DrawArc(drawPen, 485 - b1y, 175 + b1x, 50, 50, 0, 90);
            g.DrawArc(drawPen, 535 - b1y, 25 + b1x, 50, 50, 0, 90);
            g.DrawArc(drawPen, 85 - b1y, 225 + b1x, 50, 50, 0, 90);

            //runs confetti
            if (startDrop)
            {
                for (int i = 0; i < 20; i++) // 80 confetti dots
                {
                    int x = rand.Next(0, this.Width);
                    int y = rand.Next(0, this.Height);

                    int size = rand.Next(5, 12);

                    Color color = Color.FromArgb(
                        rand.Next(50, 256),
                        rand.Next(50, 256),
                        rand.Next(50, 256)
                    );

                    using (SolidBrush b = new SolidBrush(color))
                    {
                        e.Graphics.FillRectangle(b, x, y, size, size);
                    }
                }
            }
            // reveal "Happy Birthday!" as present drops
            if (showMessage || messageAlpha > 0)
            {
                Color fadeColor = Color.FromArgb(messageAlpha, Color.Yellow);
                SolidBrush msgBrush = new SolidBrush(fadeColor);

                string msg = "Happy Birthday!";
                SizeF size = e.Graphics.MeasureString(msg, birthdayFont);

                // center the text on the form
                float x = (this.Width - size.Width) / 2;
                float y = 20; // position near top

                e.Graphics.DrawString(msg, birthdayFont, msgBrush, x, y);
            }

            // CAKE FADE-IN
            if (showCake)
            {
                // colors with fade
                SolidBrush cakeBase = new SolidBrush(Color.FromArgb(cakeAlpha, 150, 90, 40));
                SolidBrush cakeFrost = new SolidBrush(Color.FromArgb(cakeAlpha, 255, 140, 200));
                SolidBrush candleBrush = new SolidBrush(Color.FromArgb(cakeAlpha, 255, 255, 255));
                SolidBrush flameBrush = new SolidBrush(Color.FromArgb(cakeAlpha, 255, 180, 0));

                // cake position 
                int cx = 200;
                int cy = 150;

                // bottom cake layer
                g.FillRectangle(cakeBase, cx, cy + 60, 200, 80);

                // frosting
                g.FillRectangle(cakeFrost, cx, cy + 30, 200, 40);

                // frosting drips 
                g.FillEllipse(cakeFrost, cx + 20, cy + 45, 25, 35);
                g.FillEllipse(cakeFrost, cx + 70, cy + 45, 25, 35);
                g.FillEllipse(cakeFrost, cx + 140, cy + 45, 25, 35);
                //candle tips
                g.FillRectangle(candleBrush, cx + 140, cy, 15, 30);
                g.FillRectangle(candleBrush, cx + 50, cy, 15, 30);
                g.FillRectangle(candleBrush, cx + 95, cy, 15, 30);
                // flame 1
                
                g.FillEllipse(flameBrush,cx + 50 + flame1X,cy - flame1H + flame1Y,  flame1W,flame1H);

                // flame 2
                g.FillEllipse(flameBrush,cx + 98 + flame2X,cy - flame2H + flame2Y, flame2W,flame2H);

                // flame 3
                g.FillEllipse(flameBrush,cx + 143 + flame3X,cy - flame3H + flame3Y,flame3W,flame3H);
            }

        }

        private void liftTimer_Tick(object sender, EventArgs e)
        {
            if (!startDrop)
            {
                lift();   // moves balloons + lid
            }
            else
            {
                dropPresent(); // makes the bottom fall
            }
            if (showCake)
            {
                //flame 1
                flame1X = flame1X + rand.Next(-1, 2);
                if (flame1X < -2) flame1X = -2;
                if (flame1X > 2) flame1X = 2;

                flame1Y = flame1Y + rand.Next(-1, 2);
                if (flame1Y < -2) flame1Y = -2;
                if (flame1Y > 2) flame1Y = 2;

                flame1H = flame1H + rand.Next(-1, 2);
                if (flame1H < 13) flame1H = 13;
                if (flame1H > 18) flame1H = 18;


                //flame 2
                flame2X = flame2X + rand.Next(-1, 2);
                if (flame2X < -2) flame2X = -2;
                if (flame2X > 2) flame2X = 2;

                flame2Y = flame2Y + rand.Next(-1, 2);
                if (flame2Y < -2) flame2Y = -2;
                if (flame2Y > 2) flame2Y = 2;

                flame2H = flame2H + rand.Next(-1, 2);
                if (flame2H < 13) flame2H = 13;
                if (flame2H > 18) flame2H = 18;


                // flame 3 
                flame3X = flame3X + rand.Next(-1, 2);
                if (flame3X < -2) flame3X = -2;
                if (flame3X > 2) flame3X = 2;

                flame3Y = flame3Y + rand.Next(-1, 2);
                if (flame3Y < -2) flame3Y = -2;
                if (flame3Y > 2) flame3Y = 2;

                flame3H = flame3H + rand.Next(-1, 2);
                if (flame3H < 13) flame3H = 13;
                if (flame3H > 18) flame3H = 18;
            }
            Invalidate();

        }
        private void lift()
        {

            b1x -= stepSize;
            b1y -= stepSize;

            // When lid and all balloons move above -150, start the drop animation
            if (b1x < -275)
            {
                startDrop = true;
            }


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Click(object sender, EventArgs e)
        {
            liftTimer.Enabled = true;
            startLable.Visible = false;
            sound.PlayLooping();

        }
        private void dropPresent()
        {
            presentY += stepSize;

            // start fading in the message once the present starts dropping
            if (messageAlpha < 255)
            {
                messageAlpha += 5;
            }
            // when present is fully off screen, stop animation
            if (presentY > this.Height)
            {
                showMessage = true;
                showCake = true;
            }
            if (showCake && cakeAlpha < 255)
            {
                cakeAlpha = cakeAlpha + 5;
                if (cakeAlpha > 255)
                {
                    cakeAlpha = 255;
                }

            }
        }
    }
}
