using System.Media;

namespace Bomb
{
    public partial class Form1 : Form
    {
        Random random = new Random();
        int speed1 = 0, speed2 = 0, score = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void bomb1_Click(object sender, EventArgs e)
        {

        }

        private void woman_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StartGame();
        }
        private void StartGame()
        {
            // Bombaları təsadüfi yerdə başlat
            bomb1.Location = new Point(random.Next(0, 575), random.Next(0, 100));
            bomb2.Location = new Point(random.Next(0, 575), random.Next(0, 100));

            // Əgər bombalar bir-birinə çox yaxın düşübsə, yenidən qoy
            while (bomb1.Bounds.IntersectsWith(bomb2.Bounds))
            {
                bomb2.Location = new Point(random.Next(0, 575), random.Next(0, 100));
            }

            MessageBox.Show("Oyun başladı! Klaviaturanın ← və → düymələrindən istifadə edərək hərəkət et.",
                "Məlumat", MessageBoxButtons.OK);

            // Oyunçunun başlanğıc vəziyyəti
            woman.Location = new Point(250, 290);
            left.Location = new Point(woman.Location.X, woman.Location.Y);
            right.Location = new Point(woman.Location.X, woman.Location.Y);

            // Görünmə vəziyyətləri
            woman.Visible = true;     // yalnız woman görünsün
            left.Visible = false;
            right.Visible = false;

            // Əsas dəyərlər
            score = 0;
            speed1 = 0;
            speed2 = 0;

            timer1.Start();
        }
        private Random rnd = new Random();
        private void timer1_Tick(object sender, EventArgs e)
        {
            // bomb1 hərəkəti
            bomb1.Top += 5;
            if (bomb1.Top >= this.ClientSize.Height)
            {
                bomb1.Top = 0;
                bomb1.Left = rnd.Next(0, this.ClientSize.Width - bomb1.Width);
            }

            // bomb2 hərəkəti
            bomb2.Top += 7;
            if (bomb2.Top >= this.ClientSize.Height)
            {
                bomb2.Top = 0;
                bomb2.Left = rnd.Next(0, this.ClientSize.Width - bomb2.Width);
            }

            // woman bombaya dəyirsə
            if (woman.Bounds.IntersectsWith(bomb1.Bounds) || woman.Bounds.IntersectsWith(bomb2.Bounds))
            {
                timer1.Stop();
                MessageBox.Show("Boom! 😢 Oyun bitdi.");
                Application.Exit();
            }

        }
        private bool CheckCollision()
        {
            return woman.Bounds.IntersectsWith(bomb1.Bounds) || woman.Bounds.IntersectsWith(bomb2.Bounds)
                || right.Bounds.IntersectsWith(bomb1.Bounds) || right.Bounds.IntersectsWith(bomb2.Bounds)
                || right.Bounds.IntersectsWith(bomb1.Bounds) || right.Bounds.IntersectsWith(bomb2.Bounds);
        }

        private void GameOver()
        {
            timer1.Stop();

            SoundPlayer explosion = new SoundPlayer("C:\\Users\\user\\Downloads\\explosion.wav");
            explosion.Play();

            DialogResult result = MessageBox.Show($"Xalın: {score}\nUduzdun! Yenidən başlamaq istəyirsən?",
                "Oyun bitdi", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
                StartGame();
            else
                this.Close();
        }

        private void MoveBombs()
        {
            speed1++;
            speed2++;
            bomb1.Top += speed1;
            bomb2.Top += speed2;

            // Əgər bomba yerə düşübsə, yuxarıdan yenidən başlasın
            if (bomb1.Top >= 560)
            {
                ResetBomb(bomb1);
                score += 10;
            }

            if (bomb2.Top >= 560)
            {
                ResetBomb(bomb2);
                score += 10;
            }
        }

        private void ResetBomb(PictureBox bomb)
        {
            bomb.Location = new Point(random.Next(0, 575), random.Next(0, 100));

            // Digəri ilə toqquşmasın
            while (bomb.Bounds.IntersectsWith(bomb1.Bounds) || bomb.Bounds.IntersectsWith(bomb2.Bounds))
            {
                bomb.Location = new Point(random.Next(0, 575), random.Next(0, 100));
            }

            if (bomb == bomb1) speed1 = 0;
            else speed2 = 0;
        }
        private void bomb2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                woman.Visible = false;
                right.Visible = false;
                left.Visible = true;

                if (left.Left > 10)
                    left.Left -= 10;

                right.Location = left.Location;
            }

            if (e.KeyCode == Keys.Right)
            {
                woman.Visible = false;
                left.Visible = false;
                right.Visible = true;

                if (right.Left < 540)
                    right.Left += 10;

                left.Location = right.Location;
            }
        }
        private void MovePlayer(PictureBox direction, int moveAmount)
        {
            woman.Visible = false;
            right.Visible = right.Visible = false;
            direction.Visible = true;

            int newLeft = direction.Left + moveAmount;
            newLeft = Math.Max(0, Math.Min(550, newLeft)); // Ekrandan çıxmasın

            direction.Left = newLeft;
            right.Location = right.Location = direction.Location;
        }
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            // woman obyektini sola və ya sağa baxan şəkillərin yerinə qaytarır
            woman.Location = new Point(left.Location.X, left.Location.Y);
            woman.Visible = true;

            left.Visible = false;
            right.Visible = false;
        }

        private void left_Click(object sender, EventArgs e)
        {

        }

        private void woman_Click_1(object sender, EventArgs e)
        {

        }
    }
}
