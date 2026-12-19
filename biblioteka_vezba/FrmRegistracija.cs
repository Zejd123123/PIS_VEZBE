
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace biblioteka_vezba
{
    public partial class FrmRegistracija : Form
    {
        public FrmRegistracija()
        {
            InitializeComponent();
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            UrediIzgled();
        }

        private void UrediIzgled()
        {
            Color navy = Color.FromArgb(23, 43, 77);
            Color krem = Color.FromArgb(242, 239, 233);
            Color tamna = Color.FromArgb(28, 39, 51);
            Color siva = Color.FromArgb(91, 104, 119);

            // Postojece kontrole
            var labele = Controls.OfType<Label>()
                .OrderBy(l => l.Top).ToList();

            var polja = Controls.OfType<TextBox>()
                .OrderBy(t => t.Top).ToList();

            var dugme = Controls.OfType<Button>().FirstOrDefault();

            // PODEŠAVANJE FORME
            Text = "Registracija - Biblioteka";
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.Sizable;
            WindowState = FormWindowState.Maximized;
            MaximizeBox = true;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = krem;
            Font = new Font("Segoe UI", 10f);

            // BIJELA KARTICA
            var kartica = new RoundedPanel
            {
                BackColor = krem,
                FillColor = Color.White,
                BorderColor = Color.FromArgb(214, 210, 200),
                Radius = 14,
                Size = new Size(340, 480)
            };

            Controls.Add(kartica);

            // CENTRIRANJE KARTICE
            void CentrirajKarticu()
            {
                kartica.Location = new Point(
                    Math.Max(0, (ClientSize.Width - kartica.Width) / 2),
                    Math.Max(0, (ClientSize.Height - kartica.Height) / 2)
                );
            }

            CentrirajKarticu();

            // Automatsko centriranje pri promjeni velicine ekrana
            Resize += (s, e) =>
            {
                CentrirajKarticu();
            };

            // NASLOV
            kartica.Controls.Add(new Label
            {
                Text = "Registracija",
                Font = new Font("Georgia", 20f, FontStyle.Bold),
                ForeColor = tamna,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(26, 22)
            });

            // PODNASLOV
            kartica.Controls.Add(new Label
            {
                Text = "Napravi nalog da pozajmiš knjigu.",
                Font = new Font("Segoe UI", 10f),
                ForeColor = siva,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(28, 66)
            });

            // POLJA ZA UNOS
            int y = 112;

            for (int i = 0; i < polja.Count; i++)
            {
                // NATPIS IZNAD POLJA
                if (i < labele.Count)
                {
                    var l = labele[i];

                    kartica.Controls.Add(l);

                    l.AutoSize = true;
                    l.Font = new Font(
                        "Segoe UI", 9.5f, FontStyle.Bold
                    );
                    l.ForeColor = tamna;
                    l.BackColor = Color.Transparent;
                    l.Location = new Point(28, y);
                }

                // TEKSTUALNO POLJE
                var t = polja[i];

                kartica.Controls.Add(t);

                t.Font = new Font("Segoe UI", 11f);
                t.BorderStyle = BorderStyle.FixedSingle;
                t.Width = 284;
                t.Location = new Point(28, y + 22);

                y += 66;
            }

            // POSLJEDNJE POLJE JE LOZINKA
            if (polja.Count > 0)
            {
                polja.Last().UseSystemPasswordChar = true;
            }

            // DUGME ZA REGISTRACIJU
            if (dugme != null)
            {
                kartica.Controls.Add(dugme);

                dugme.Text = "Registruj se";
                dugme.Size = new Size(284, 46);
                dugme.Location = new Point(28, y + 14);

                dugme.FlatStyle = FlatStyle.Flat;
                dugme.FlatAppearance.BorderSize = 0;

                dugme.FlatAppearance.MouseOverBackColor =
                    Color.FromArgb(35, 60, 105);

                dugme.FlatAppearance.MouseDownBackColor =
                    Color.FromArgb(17, 33, 60);

                dugme.UseVisualStyleBackColor = false;
                dugme.BackColor = navy;
                dugme.ForeColor = Color.White;

                dugme.Font = new Font(
                    "Segoe UI", 12f, FontStyle.Bold
                );

                dugme.Cursor = Cursors.Hand;

                dugme.Region = new Region(
                    Zaobljeno.Putanja(
                        new Rectangle(
                            0, 0, dugme.Width, dugme.Height
                        ),
                        10
                    )
                );

                AcceptButton = dugme;
            }

            // LINK ZA POVRATAK NA PRIJAVU
            var link = new LinkLabel
            {
                Text = "Već imaš nalog? Prijavi se",
                AutoSize = false,
                Size = new Size(284, 24),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(28, y + 76),
                Font = new Font(
                    "Segoe UI", 10f, FontStyle.Bold
                ),
                LinkColor = Color.FromArgb(11, 80, 160),
                ActiveLinkColor = navy,
                VisitedLinkColor = Color.FromArgb(11, 80, 160),
                LinkBehavior = LinkBehavior.HoverUnderline,
                BackColor = Color.Transparent
            };

            link.LinkClicked += (s, e) => Close();

            kartica.Controls.Add(link);
        }

        // REGISTRACIJA KORISNIKA
        private void btnRegistracija_Click(object sender, EventArgs e)
        {
            string ime = txtIme.Text.Trim();
            string prezime = txtPrezime.Text.Trim();
            string email = txtEmail.Text.Trim();
            string lozinka = txtLozinka.Text;

            if (ime == "" || prezime == "" ||
                email == "" || lozinka.Length < 6)
            {
                MessageBox.Show(
                    "Popuni sva polja, lozinka mora imati bar 6 karaktera."
                );
                return;
            }

            string hash = BCrypt.Net.BCrypt.HashPassword(lozinka);

            try
            {
                using (var conn = new MySqlConnection(Db.ConnStr))
                {
                    conn.Open();

                    string sql =
                        "INSERT INTO korisnici (ime, prezime, email, lozinka) " +
                        "VALUES (@ime, @prezime, @email, @lozinka)";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ime", ime);
                        cmd.Parameters.AddWithValue("@prezime", prezime);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@lozinka", hash);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Nalog je napravljen. Sada se možeš prijaviti."
                );

                this.Close();
            }
            catch (MySqlException ex)
            {
                // 1062 = email vec postoji
                if (ex.Number == 1062)
                {
                    MessageBox.Show(
                        "Taj email je već registrovan."
                    );
                }
                else
                {
                    MessageBox.Show(
                        "Greška sa bazom: " + ex.Message
                    );
                }
            }
        }

        private void FrmRegistracija_Load(object sender, EventArgs e)
        {
        }
    }
}
