using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace biblioteka_vezba
{
    public partial class FrmKorisnik : Form
    {
        // koliko kasnjenja je dovoljno da se pozajmljivanje blokira
        public const int MaxKasnjenja = 5;

        // najvise knjiga koje korisnik moze imati kod sebe istovremeno
        public const int MaxPozajmica = 2;

        private Label lblDobrodosli;
        private TextBox txtPretraga;
        private ComboBox cmbKategorija;
        private DataGridView dgvKnjige;
        private DataGridView dgvMoje;
        private RoundedButton btnPozajmi;
        private RoundedButton btnVrati;
        private RoundedButton btnOdjava;

        // elementi koji se rasporedjuju pri promeni velicine prozora
        private Panel pnlGlavni;
        private RoundedPanel pnlHeader;
        private RoundedPanel pnlFilter;
        private Panel pnlRazdvojnik;
        private Label lblIkonaFilter;
        private Label lblMoje;
        private LinkLabel lnkIstorija;

        private bool _gotovo = false;
        private bool _spremno = false;

        private static readonly Color Navy = Color.FromArgb(23, 43, 77);
        private static readonly Color Krem = Color.FromArgb(242, 239, 233);
        private static readonly Color Zlatna = Color.FromArgb(229, 185, 107);
        private static readonly Color Tamna = Color.FromArgb(28, 39, 51);

        public FrmKorisnik()
        {
            InitializeComponent();
            Inicijalizuj();
        }

        // ako je Load povezan u dizajneru, poziva se i odavde, ali se izvrsi samo jednom
        private void FrmKorisnik_Load(object sender, EventArgs e)
        {
            Inicijalizuj();
        }

        // ostavljeno samo da Designer.cs ne baca gresku ako jos pominje label1
        private void label1_Click(object sender, EventArgs e) { }

        private void Inicijalizuj()
        {
            if (_gotovo) return;
            _gotovo = true;

            IzgradiIzgled();
            lblDobrodosli.Text = "Dobrodošao, " + Sesija.Ime + "!";

            dgvKnjige.ReadOnly = true;
            dgvKnjige.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKnjige.MultiSelect = false;
            dgvKnjige.AllowUserToAddRows = false;
            dgvKnjige.RowHeadersVisible = false;
            dgvKnjige.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            UcitajKategorije();
            _spremno = true;
            UcitajKnjige();
            UcitajMoje();
        }

        // ------------------------------------------------------------------
        // PROVERE (koriste se i u istoriji)
        // ------------------------------------------------------------------

        // broji pozajmice vracene nakon roka + one koje su nevracene a rok je prosao
        public static int BrojKasnjenja(int korisnikId)
        {
            string sql = @"
                SELECT COUNT(*) FROM pozajmice
                WHERE korisnik_id = @korisnik
                  AND ( (datum_vracanja IS NOT NULL AND datum_vracanja > rok_vracanja)
                     OR (datum_vracanja IS NULL AND rok_vracanja < CURDATE()) )";

            using (var conn = new MySqlConnection(Db.ConnStr))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@korisnik", korisnikId);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // koliko knjiga korisnik trenutno ima kod sebe (nevracene pozajmice)
        public static int BrojAktivnihPozajmica(int korisnikId)
        {
            using (var conn = new MySqlConnection(Db.ConnStr))
            using (var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM pozajmice WHERE korisnik_id = @korisnik AND datum_vracanja IS NULL", conn))
            {
                cmd.Parameters.AddWithValue("@korisnik", korisnikId);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // status poslednjeg zahteva za odobrenje: "na_cekanju", "odobren", "odbijen",
        // ili null ako nema aktivnog zahteva (nema nijednog ili je poslednji vec iskoriscen)
        public static string StatusZahteva(int korisnikId, out int zahtevId)
        {
            zahtevId = 0;

            using (var conn = new MySqlConnection(Db.ConnStr))
            using (var cmd = new MySqlCommand(
                "SELECT id, status FROM zahtevi WHERE korisnik_id = @korisnik ORDER BY id DESC LIMIT 1", conn))
            {
                cmd.Parameters.AddWithValue("@korisnik", korisnikId);
                conn.Open();

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;

                    string status = r.GetString("status");
                    if (status == "iskorisceno") return null;

                    zahtevId = r.GetInt32("id");
                    return status;
                }
            }
        }

        // ------------------------------------------------------------------
        // IZGLED
        // ------------------------------------------------------------------

        private void IzgradiIzgled()
        {
            Text = "Biblioteka - Korisnik";
            MinimumSize = new Size(1000, 680);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;    // preko celog ekrana
            Font = new Font("Segoe UI", 10f);

            // leva tamna traka sa naslovom
            var pnlSide = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = Navy };
            pnlSide.Controls.Add(new Label
            {
                Text = "BIBLIOTEKA",
                ForeColor = Zlatna,
                Font = new Font("Georgia", 18f, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 70),
                Size = new Size(230, 44)
            });
            pnlSide.Controls.Add(new Panel { BackColor = Zlatna, Location = new Point(35, 122), Size = new Size(160, 2) });

            pnlGlavni = new Panel { Dock = DockStyle.Fill, BackColor = Krem };
            Controls.Add(pnlGlavni);
            Controls.Add(pnlSide);

            // zaglavlje sa pozdravom
            pnlHeader = new RoundedPanel
            {
                FillColor = Navy,
                Radius = 16
            };
            pnlHeader.Controls.Add(new Label
            {
                Text = "\uE77B",
                Font = new Font("Segoe MDL2 Assets", 28f),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(22, 16)
            });
            lblDobrodosli = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location = new Point(88, 14)
            };
            pnlHeader.Controls.Add(lblDobrodosli);

            // traka sa pretragom i filterom
            pnlFilter = new RoundedPanel
            {
                FillColor = Color.FromArgb(247, 245, 240),
                BorderColor = Color.FromArgb(214, 210, 200),
                Radius = 14
            };
            pnlFilter.Controls.Add(new Label
            {
                Text = "\uE721",
                Font = new Font("Segoe MDL2 Assets", 18f),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(20, 16)
            });

            txtPretraga = new TextBox
            {
                Font = new Font("Segoe UI", 12f),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(60, 16),
                Width = 400
            };
            txtPretraga.TextChanged += txtPretraga_TextChanged;
            pnlFilter.Controls.Add(txtPretraga);
            txtPretraga.HandleCreated += (s, a) => txtPretraga.SetPlaceholder("Pretraži knjige...");

            pnlRazdvojnik = new Panel { BackColor = Tamna, Size = new Size(1, 40) };
            pnlFilter.Controls.Add(pnlRazdvojnik);

            lblIkonaFilter = new Label
            {
                Text = "\uE71C",
                Font = new Font("Segoe MDL2 Assets", 18f),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                AutoSize = true
            };
            pnlFilter.Controls.Add(lblIkonaFilter);

            cmbKategorija = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 12f),
                Width = 260
            };
            cmbKategorija.SelectedIndexChanged += cmbKategorija_SelectedIndexChanged;
            pnlFilter.Controls.Add(cmbKategorija);

            // tabela sa dostupnim knjigama (gornja)
            dgvKnjige = new DataGridView
            {
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                GridColor = Color.FromArgb(208, 213, 221),
                CellBorderStyle = DataGridViewCellBorderStyle.Single,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 42
            };
            dgvKnjige.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(221, 227, 238);
            dgvKnjige.ColumnHeadersDefaultCellStyle.ForeColor = Tamna;
            dgvKnjige.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(221, 227, 238);
            dgvKnjige.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            dgvKnjige.DefaultCellStyle.Font = new Font("Segoe UI", 12f);
            dgvKnjige.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvKnjige.DefaultCellStyle.SelectionBackColor = Color.FromArgb(11, 107, 211);
            dgvKnjige.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvKnjige.RowTemplate.Height = 38;

            // dugmad pri dnu: Pozajmi (levo), Vrati (pored), Odjava (desno)
            btnPozajmi = new RoundedButton
            {
                Text = "Pozajmi knjigu",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                FillColor = Navy,
                HoverColor = Color.FromArgb(35, 60, 105)
            };
            btnPozajmi.Click += btnPozajmi_Click;

            btnVrati = new RoundedButton
            {
                Text = "Vrati knjigu",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Navy,
                FillColor = Zlatna,
                HoverColor = Color.FromArgb(214, 168, 86)
            };
            btnVrati.Click += btnVrati_Click;

            btnOdjava = new RoundedButton
            {
                Text = "Odjava",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Navy,
                FillColor = Color.FromArgb(253, 252, 250),
                HoverColor = Color.FromArgb(232, 236, 244),
                BorderColor = Navy,
                BorderWidth = 2
            };
            btnOdjava.Click += btnOdjava_Click;

            pnlGlavni.Controls.Add(pnlHeader);
            pnlGlavni.Controls.Add(pnlFilter);
            pnlGlavni.Controls.Add(dgvKnjige);
            pnlGlavni.Controls.Add(btnPozajmi);
            pnlGlavni.Controls.Add(btnVrati);
            pnlGlavni.Controls.Add(btnOdjava);

            DodajMojePozajmice(pnlGlavni);

            // raspored se racuna iznova pri svakoj promeni velicine prozora
            pnlGlavni.Resize += (s, e) => Rasporedi();
            Shown += (s, e) => Rasporedi();
            Rasporedi();
        }

        // sve se razvlaci preko cele povrsine, tabele dele visinu izmedju sebe
        private void Rasporedi()
        {
            if (pnlGlavni == null || dgvMoje == null) return;

            int w = pnlGlavni.ClientSize.Width;
            int h = pnlGlavni.ClientSize.Height;
            if (w < 200 || h < 200) return;

            int margina = Math.Max(24, w / 24);
            int gore = 32;
            int dole = 32;
            int sirina = w - 2 * margina;

            // zaglavlje
            pnlHeader.SetBounds(margina, gore, sirina, 72);

            // filter traka
            pnlFilter.SetBounds(margina, pnlHeader.Bottom + 14, sirina, 64);

            int txtSirina = Math.Max(260, (int)(sirina * 0.42));
            txtPretraga.Width = txtSirina;
            txtPretraga.Top = (pnlFilter.Height - txtPretraga.Height) / 2;

            int xRazd = txtPretraga.Right + 24;
            pnlRazdvojnik.Location = new Point(xRazd, (pnlFilter.Height - pnlRazdvojnik.Height) / 2);

            lblIkonaFilter.Location = new Point(xRazd + 24, (pnlFilter.Height - lblIkonaFilter.Height) / 2);

            cmbKategorija.Location = new Point(lblIkonaFilter.Right + 12, (pnlFilter.Height - cmbKategorija.Height) / 2);
            cmbKategorija.Width = Math.Min(300, Math.Max(180, sirina - cmbKategorija.Left - 24));

            // dugmad pri dnu
            int btnV = 60;
            int btnY = h - dole - btnV;
            btnPozajmi.SetBounds(margina, btnY, 260, btnV);
            btnVrati.SetBounds(margina + 276, btnY, 260, btnV);
            btnOdjava.SetBounds(margina + sirina - 170, btnY, 170, btnV);

            // dve tabele dele prostor izmedju filtera i dugmadi
            int pocetak = pnlFilter.Bottom + 16;
            int kraj = btnY - 16;
            int razmak = 12, visinaNaslova = 28, razmak2 = 4;
            int raspolozivo = Math.Max(160, kraj - pocetak - razmak - visinaNaslova - razmak2);

            int visinaKnjige = (int)(raspolozivo * 0.58);
            int visinaMoje = raspolozivo - visinaKnjige;

            dgvKnjige.SetBounds(margina, pocetak, sirina, visinaKnjige);

            int yNaslov = dgvKnjige.Bottom + razmak;
            lblMoje.Location = new Point(margina, yNaslov);
            lnkIstorija.SetBounds(margina + sirina - 240, yNaslov, 240, visinaNaslova);

            dgvMoje.SetBounds(margina, yNaslov + visinaNaslova + razmak2, sirina, visinaMoje);
        }

        private void DodajMojePozajmice(Panel roditelj)
        {
            lblMoje = new Label
            {
                Text = "Moje pozajmice",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                AutoSize = true
            };

            // link koji otvara celu istoriju
            lnkIstorija = new LinkLabel
            {
                Text = "Istorija pozajmica →",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                LinkColor = Color.FromArgb(11, 80, 160),
                ActiveLinkColor = Navy,
                VisitedLinkColor = Color.FromArgb(11, 80, 160),
                LinkBehavior = LinkBehavior.HoverUnderline,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 11.5f)
            };
            lnkIstorija.LinkClicked += (s, e) =>
            {
                using (var f = new FrmIstorija())
                    f.ShowDialog(this);
            };

            dgvMoje = new DataGridView
            {
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                GridColor = Color.FromArgb(208, 213, 221),
                CellBorderStyle = DataGridViewCellBorderStyle.Single,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 38
            };
            dgvMoje.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(221, 227, 238);
            dgvMoje.ColumnHeadersDefaultCellStyle.ForeColor = Tamna;
            dgvMoje.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(221, 227, 238);
            dgvMoje.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            dgvMoje.DefaultCellStyle.Font = new Font("Segoe UI", 11.5f);
            dgvMoje.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvMoje.DefaultCellStyle.SelectionBackColor = Color.FromArgb(11, 107, 211);
            dgvMoje.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvMoje.RowTemplate.Height = 34;

            roditelj.Controls.Add(lblMoje);
            roditelj.Controls.Add(lnkIstorija);
            roditelj.Controls.Add(dgvMoje);
        }

        // ------------------------------------------------------------------
        // PODACI
        // ------------------------------------------------------------------

        private void UcitajKategorije()
        {
            var dt = new DataTable();
            using (var conn = new MySqlConnection(Db.ConnStr))
            {
                new MySqlDataAdapter("SELECT id, naziv FROM kategorije ORDER BY naziv", conn).Fill(dt);
            }

            DataRow sve = dt.NewRow();
            sve["id"] = 0;
            sve["naziv"] = "Sve kategorije";
            dt.Rows.InsertAt(sve, 0);

            cmbKategorija.DisplayMember = "naziv";
            cmbKategorija.ValueMember = "id";
            cmbKategorija.DataSource = dt;
        }

        private void UcitajKnjige()
        {
            if (!_spremno) return;

            string sql = @"
                SELECT k.id, k.naslov AS Naslov, k.autor AS Autor, k.godina_izdanja AS Godina,
                       c.naziv AS Kategorija, k.kolicina - COUNT(p.id) AS Dostupno
                FROM knjige k
                JOIN kategorije c ON c.id = k.kategorija_id
                LEFT JOIN pozajmice p ON p.knjiga_id = k.id AND p.datum_vracanja IS NULL
                WHERE (k.naslov LIKE @q OR k.autor LIKE @q)
                  AND (@kat = 0 OR k.kategorija_id = @kat)
                GROUP BY k.id, k.naslov, k.autor, k.godina_izdanja, c.naziv, k.kolicina
                HAVING Dostupno > 0
                ORDER BY k.naslov";

            try
            {
                var dt = new DataTable();
                using (var conn = new MySqlConnection(Db.ConnStr))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@q", "%" + txtPretraga.Text.Trim() + "%");
                    cmd.Parameters.AddWithValue("@kat", Convert.ToInt32(cmbKategorija.SelectedValue));
                    new MySqlDataAdapter(cmd).Fill(dt);
                }

                dgvKnjige.DataSource = dt;
                dgvKnjige.Columns["id"].Visible = false;
                PrilagodiKolone();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Greška sa bazom: " + ex.Message);
            }
        }

        private void PrilagodiKolone()
        {
            dgvKnjige.Columns["Naslov"].FillWeight = 30;
            dgvKnjige.Columns["Autor"].FillWeight = 26;
            dgvKnjige.Columns["Godina"].FillWeight = 10;
            dgvKnjige.Columns["Kategorija"].FillWeight = 20;
            dgvKnjige.Columns["Dostupno"].FillWeight = 14;
            dgvKnjige.Columns["Dostupno"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvKnjige.Columns["Dostupno"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void UcitajMoje()
        {
            string sql = @"
                SELECT p.id, k.naslov AS Naslov, k.autor AS Autor,
                       p.datum_pozajmice AS Pozajmljeno, p.rok_vracanja AS Rok,
                       DATEDIFF(p.rok_vracanja, CURDATE()) AS Preostalo
                FROM pozajmice p
                JOIN knjige k ON k.id = p.knjiga_id
                WHERE p.korisnik_id = @korisnik AND p.datum_vracanja IS NULL
                ORDER BY p.rok_vracanja";

            try
            {
                var dt = new DataTable();
                using (var conn = new MySqlConnection(Db.ConnStr))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@korisnik", Sesija.Id);
                    new MySqlDataAdapter(cmd).Fill(dt);
                }

                dgvMoje.DataSource = dt;

                dgvMoje.Columns["id"].Visible = false;
                dgvMoje.Columns["Pozajmljeno"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgvMoje.Columns["Rok"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgvMoje.Columns["Rok"].HeaderText = "Rok vraćanja";
                dgvMoje.Columns["Preostalo"].HeaderText = "Preostalo dana";
                dgvMoje.Columns["Preostalo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvMoje.Columns["Preostalo"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                // rok je prosao, red ide u crveno
                foreach (DataGridViewRow red in dgvMoje.Rows)
                {
                    if (Convert.ToInt32(red.Cells["Preostalo"].Value) < 0)
                    {
                        red.DefaultCellStyle.BackColor = Color.MistyRose;
                        red.DefaultCellStyle.ForeColor = Color.Firebrick;
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Greška sa bazom: " + ex.Message);
            }
        }

        private void txtPretraga_TextChanged(object sender, EventArgs e) { UcitajKnjige(); }
        private void cmbKategorija_SelectedIndexChanged(object sender, EventArgs e) { UcitajKnjige(); }

        // ------------------------------------------------------------------
        // AKCIJE
        // ------------------------------------------------------------------

        private void btnPozajmi_Click(object sender, EventArgs e)
        {
            if (dgvKnjige.CurrentRow == null)
            {
                MessageBox.Show("Izaberi knjigu iz liste.");
                return;
            }

            int knjigaId = Convert.ToInt32(dgvKnjige.CurrentRow.Cells["id"].Value);
            string naslov = Convert.ToString(dgvKnjige.CurrentRow.Cells["Naslov"].Value);

            // id odobrenog zahteva koji ce se potrositi ovom pozajmicom (0 = nema ga)
            int zahtevZaIskoriscenje = 0;

            try
            {
                // 0) provera limita: najvise MaxPozajmica knjiga istovremeno
                int trenutno = BrojAktivnihPozajmica(Sesija.Id);
                if (trenutno >= MaxPozajmica)
                {
                    MessageBox.Show(
                        "Već imaš pozajmljeno " + trenutno + " knjige (limit je " + MaxPozajmica + ").\n\n" +
                        "Prvo vrati jednu od njih pa možeš pozajmiti novu.",
                        "Limit pozajmica", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 1) provera kasnjenja
                int kasnjenja = BrojKasnjenja(Sesija.Id);
                if (kasnjenja >= MaxKasnjenja)
                {
                    int zahtevId;
                    string statusZahteva = StatusZahteva(Sesija.Id, out zahtevId);

                    if (statusZahteva == "odobren")
                    {
                        // admin je odobrio jednu pozajmicu, nastavlja se dalje
                        zahtevZaIskoriscenje = zahtevId;
                    }
                    else if (statusZahteva == "na_cekanju")
                    {
                        MessageBox.Show(
                            "Blokiran si zbog kašnjenja (" + kasnjenja + " puta), a tvoj zahtev je već poslat.\n\n" +
                            "Pozajmljivanje je moguće kad ga admin odobri.",
                            "Zahtev čeka odobrenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    else
                    {
                        string uvod = statusZahteva == "odbijen"
                            ? "Admin je odbio tvoj prethodni zahtev.\n\n"
                            : "";

                        var odgovor = MessageBox.Show(
                            uvod + "Blokiran si zbog kašnjenja sa vraćanjem (" + kasnjenja + " puta, limit je " + MaxKasnjenja + ").\n\n" +
                            "Da li želiš da pošalješ zahtev adminu da ti odobri pozajmicu?",
                            "Pozajmljivanje blokirano", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                        if (odgovor == DialogResult.Yes)
                            PosaljiZahtev();

                        return;
                    }
                }

                // 2) provera da isti korisnik vec nema ovu knjigu kod sebe
                int vecImas;
                using (var conn = new MySqlConnection(Db.ConnStr))
                using (var cmd = new MySqlCommand(
                    @"SELECT COUNT(*) FROM pozajmice
                      WHERE korisnik_id = @korisnik AND knjiga_id = @knjiga AND datum_vracanja IS NULL", conn))
                {
                    cmd.Parameters.AddWithValue("@korisnik", Sesija.Id);
                    cmd.Parameters.AddWithValue("@knjiga", knjigaId);
                    conn.Open();
                    vecImas = Convert.ToInt32(cmd.ExecuteScalar());
                }

                if (vecImas > 0)
                {
                    MessageBox.Show(
                        "Knjigu „" + naslov + "“ već imaš pozajmljenu. Prvo je vrati pa je možeš ponovo uzeti.",
                        "Već pozajmljeno", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 3) upis, uslovi su ponovo u samom upitu da dva korisnika ne uzmu poslednji primerak
                string sql = @"
                    INSERT INTO pozajmice (korisnik_id, knjiga_id, datum_pozajmice, rok_vracanja)
                    SELECT @korisnik, @knjiga, CURDATE(), DATE_ADD(CURDATE(), INTERVAL 14 DAY)
                    FROM knjige k
                    WHERE k.id = @knjiga
                      AND k.kolicina > (SELECT COUNT(*) FROM pozajmice
                                        WHERE knjiga_id = @knjiga AND datum_vracanja IS NULL)
                      AND NOT EXISTS (SELECT 1 FROM pozajmice
                                      WHERE knjiga_id = @knjiga AND korisnik_id = @korisnik
                                        AND datum_vracanja IS NULL)
                      AND (SELECT COUNT(*) FROM pozajmice
                           WHERE korisnik_id = @korisnik AND datum_vracanja IS NULL) < @maxPozajmica";

                int upisano;
                using (var conn = new MySqlConnection(Db.ConnStr))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@korisnik", Sesija.Id);
                    cmd.Parameters.AddWithValue("@knjiga", knjigaId);
                    cmd.Parameters.AddWithValue("@maxPozajmica", MaxPozajmica);
                    conn.Open();
                    upisano = cmd.ExecuteNonQuery();
                }

                if (upisano == 0)
                {
                    MessageBox.Show("Pozajmljivanje nije uspelo: knjiga više nije dostupna ili si dostigao limit od " + MaxPozajmica + " knjige.");
                }
                else
                {
                    // odobrenje važi za jednu pozajmicu, pa se ovde troši
                    if (zahtevZaIskoriscenje > 0)
                        IskoristiZahtev(zahtevZaIskoriscenje);

                    MessageBox.Show("Pozajmljeno. Rok za vraćanje je 14 dana.");
                }

                UcitajKnjige();
                UcitajMoje();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Greška sa bazom: " + ex.Message);
            }
        }

        private void PosaljiZahtev()
        {
            using (var conn = new MySqlConnection(Db.ConnStr))
            using (var cmd = new MySqlCommand(
                "INSERT INTO zahtevi (korisnik_id, status) VALUES (@korisnik, 'na_cekanju')", conn))
            {
                cmd.Parameters.AddWithValue("@korisnik", Sesija.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show(
                "Zahtev je poslat adminu. Kad ga odobri, moći ćeš da pozajmiš jednu knjigu.",
                "Zahtev poslat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void IskoristiZahtev(int zahtevId)
        {
            using (var conn = new MySqlConnection(Db.ConnStr))
            using (var cmd = new MySqlCommand(
                "UPDATE zahtevi SET status = 'iskorisceno' WHERE id = @id AND status = 'odobren'", conn))
            {
                cmd.Parameters.AddWithValue("@id", zahtevId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void btnVrati_Click(object sender, EventArgs e)
        {
            if (dgvMoje.CurrentRow == null)
            {
                MessageBox.Show("Izaberi knjigu iz tabele „Moje pozajmice“.");
                return;
            }

            int pozajmicaId = Convert.ToInt32(dgvMoje.CurrentRow.Cells["id"].Value);
            string naslov = dgvMoje.CurrentRow.Cells["Naslov"].Value.ToString();

            var odgovor = MessageBox.Show(
                "Da li želiš da vratiš knjigu „" + naslov + "“?",
                "Vraćanje knjige", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (odgovor != DialogResult.Yes) return;

            // pozajmica ostaje u bazi kao istorija, samo dobija datum vracanja
            string sql = @"UPDATE pozajmice SET datum_vracanja = CURDATE()
                           WHERE id = @id AND korisnik_id = @korisnik AND datum_vracanja IS NULL";

            try
            {
                int izmenjeno;
                using (var conn = new MySqlConnection(Db.ConnStr))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", pozajmicaId);
                    cmd.Parameters.AddWithValue("@korisnik", Sesija.Id);
                    conn.Open();
                    izmenjeno = cmd.ExecuteNonQuery();
                }

                if (izmenjeno == 0)
                    MessageBox.Show("Ova knjiga je već vraćena.");
                else
                    MessageBox.Show("Knjiga je vraćena.");

                UcitajKnjige();
                UcitajMoje();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Greška sa bazom: " + ex.Message);
            }
        }

        private void btnOdjava_Click(object sender, EventArgs e)
        {
            Sesija.Id = 0;
            Sesija.Ime = null;
            Sesija.Uloga = null;
            this.Close();
        }
    }

    // ----------------------------------------------------------------------
    // PROZOR SA ISTORIJOM POZAJMICA (pravi se iz koda, nema Designer fajl)
    // ----------------------------------------------------------------------

    public class FrmIstorija : Form
    {
        private static readonly Color Navy = Color.FromArgb(23, 43, 77);
        private static readonly Color Krem = Color.FromArgb(242, 239, 233);
        private static readonly Color Tamna = Color.FromArgb(28, 39, 51);
        private static readonly Color Siva = Color.FromArgb(91, 104, 119);

        private readonly DataGridView _grid;
        private readonly Label _sazetak;

        public FrmIstorija()
        {
            Text = "Istorija pozajmica";
            ClientSize = new Size(860, 540);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Krem;
            Font = new Font("Segoe UI", 10f);

            var naslov = new Label
            {
                Text = "Istorija pozajmica",
                Font = new Font("Georgia", 20f, FontStyle.Bold),
                ForeColor = Tamna,
                AutoSize = true,
                Location = new Point(24, 18)
            };

            _sazetak = new Label
            {
                Font = new Font("Segoe UI", 11f),
                ForeColor = Siva,
                AutoSize = true,
                Location = new Point(27, 62)
            };

            _grid = new DataGridView
            {
                Location = new Point(24, 100),
                Size = new Size(812, 370),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                GridColor = Color.FromArgb(208, 213, 221),
                CellBorderStyle = DataGridViewCellBorderStyle.Single,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 36
            };
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(221, 227, 238);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Tamna;
            _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(221, 227, 238);
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            _grid.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f);
            _grid.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(11, 107, 211);
            _grid.DefaultCellStyle.SelectionForeColor = Color.White;
            _grid.RowTemplate.Height = 32;

            var btnZatvori = new RoundedButton
            {
                Text = "Zatvori",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                FillColor = Navy,
                HoverColor = Color.FromArgb(35, 60, 105),
                Location = new Point(686, 484),
                Size = new Size(150, 42),
                Radius = 10
            };
            btnZatvori.Click += (s, e) => Close();
            CancelButton = btnZatvori;   // Esc zatvara prozor

            Controls.Add(naslov);
            Controls.Add(_sazetak);
            Controls.Add(_grid);
            Controls.Add(btnZatvori);

            Ucitaj();
        }

        private void Ucitaj()
        {
            string sql = @"
                SELECT k.naslov AS Naslov, k.autor AS Autor,
                       p.datum_pozajmice AS Pozajmljeno, p.rok_vracanja AS Rok, p.datum_vracanja AS Vraceno,
                       CASE
                         WHEN p.datum_vracanja IS NULL AND p.rok_vracanja < CURDATE() THEN 'Kasni'
                         WHEN p.datum_vracanja IS NULL THEN 'U roku'
                         WHEN p.datum_vracanja > p.rok_vracanja THEN 'Vraćeno kasno'
                         ELSE 'Vraćeno na vreme'
                       END AS Status
                FROM pozajmice p
                JOIN knjige k ON k.id = p.knjiga_id
                WHERE p.korisnik_id = @korisnik
                ORDER BY p.datum_pozajmice DESC, p.id DESC";

            try
            {
                var dt = new DataTable();
                using (var conn = new MySqlConnection(Db.ConnStr))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@korisnik", Sesija.Id);
                    new MySqlDataAdapter(cmd).Fill(dt);
                }

                _grid.DataSource = dt;
                _grid.Columns["Rok"].HeaderText = "Rok vraćanja";
                _grid.Columns["Vraceno"].HeaderText = "Vraćeno";
                _grid.Columns["Pozajmljeno"].DefaultCellStyle.Format = "dd.MM.yyyy.";
                _grid.Columns["Rok"].DefaultCellStyle.Format = "dd.MM.yyyy.";
                _grid.Columns["Vraceno"].DefaultCellStyle.Format = "dd.MM.yyyy.";
                _grid.Columns["Naslov"].FillWeight = 28;
                _grid.Columns["Autor"].FillWeight = 20;
                _grid.Columns["Pozajmljeno"].FillWeight = 14;
                _grid.Columns["Rok"].FillWeight = 14;
                _grid.Columns["Vraceno"].FillWeight = 14;
                _grid.Columns["Status"].FillWeight = 18;

                foreach (DataGridViewRow red in _grid.Rows)
                {
                    string status = Convert.ToString(red.Cells["Status"].Value);
                    if (status == "Kasni")
                    {
                        red.DefaultCellStyle.BackColor = Color.MistyRose;
                        red.DefaultCellStyle.ForeColor = Color.Firebrick;
                    }
                    else if (status == "Vraćeno kasno")
                    {
                        red.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 220);
                        red.DefaultCellStyle.ForeColor = Color.FromArgb(160, 90, 0);
                    }
                    else if (status == "Vraćeno na vreme")
                    {
                        red.DefaultCellStyle.ForeColor = Siva;
                    }
                }

                int kasnjenja = FrmKorisnik.BrojKasnjenja(Sesija.Id);
                string tekst = "Ukupno pozajmica: " + dt.Rows.Count +
                               "     |     Kašnjenja: " + kasnjenja + " (blokada pri " + FrmKorisnik.MaxKasnjenja + ")";

                if (kasnjenja >= FrmKorisnik.MaxKasnjenja)
                {
                    int zahtevId;
                    string zahtev = FrmKorisnik.StatusZahteva(Sesija.Id, out zahtevId);

                    if (zahtev == "odobren")
                    {
                        tekst += "  –  admin je odobrio jednu pozajmicu";
                        _sazetak.ForeColor = Color.FromArgb(30, 110, 60);
                    }
                    else if (zahtev == "na_cekanju")
                    {
                        tekst += "  –  blokirano, zahtev čeka odobrenje";
                        _sazetak.ForeColor = Color.Firebrick;
                    }
                    else if (zahtev == "odbijen")
                    {
                        tekst += "  –  blokirano, zahtev je odbijen";
                        _sazetak.ForeColor = Color.Firebrick;
                    }
                    else
                    {
                        tekst += "  –  pozajmljivanje je blokirano";
                        _sazetak.ForeColor = Color.Firebrick;
                    }
                }

                _sazetak.Text = tekst;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Greška sa bazom: " + ex.Message);
            }
        }
    }
}