using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace biblioteka_vezba
{
    public partial class FrmAdmin : Form
    {
        // boje
        private static readonly Color Navy = Color.FromArgb(23, 43, 77);
        private static readonly Color Krem = Color.FromArgb(242, 239, 233);
        private static readonly Color Zlatna = Color.FromArgb(229, 185, 107);
        private static readonly Color Tamna = Color.FromArgb(28, 39, 51);
        private static readonly Color Siva = Color.FromArgb(91, 104, 119);
        private static readonly Color Crvena = Color.FromArgb(214, 40, 40);
        private static readonly Color KarticaBoja = Color.FromArgb(247, 245, 240);
        private static readonly Color Okvir = Color.FromArgb(214, 210, 200);

        // zaglavlje i navigacija
        private Label _lblPozdrav, _lblDatum, _lblVreme;
        private Timer _sat;
        private readonly Panel[] _stranice = new Panel[6];
        private readonly NavButton[] _nav = new NavButton[6];
        private NavButton _navOdjava;

        // pocetna
        private Label _valKnjiga, _valKorisnika, _valAktivne, _valKasnjenja;
        private DonutPanel _donut;
        private Label _lblDostupne, _lblPozajmljene, _lblKasnjenjaLeg, _lblUkupno;
        private DataGridView _gridPoslednje, _gridKorisniciMali;
        private BarListPanel _barovi;

        // izvestaji
        private DateTimePicker _datumOdIzvestaja, _datumDoIzvestaja;
        private readonly List<RoundedButton> _dugmiciPerioda = new List<RoundedButton>();
        private int _izabraniBrziPeriod = 3;
        private Label _lblUkupnoIzvestaj, _lblVracenoIzvestaj, _lblAktivnoIzvestaj, _lblKasniIzvestaj;
        private Label _lblStopaVracanja, _lblStopaKasnjenja, _lblProsekMesecno;
        private ReportChartPanel _grafikPozajmica, _grafikKnjiga;

        // ostale stranice
        private DataGridView _gridKorisnici, _gridKnjige, _gridPozajmice, _gridZahtevi;
        private TextBox _txtNaslov, _txtAutor;
        private NumericUpDown _numGodina, _numKolicina;
        private ComboBox _cmbKategorija;
        private CheckBox _chkAktivne, _chkCekanje;

        // pretraga na stranici Korisnici
        private TextBox _txtKorPretraga;
        private ComboBox _cmbKorisnik, _cmbUloga;
        private CheckBox _chkBlokirani;
        private Label _lblBrojKorisnika;
        private bool _filtriranje = false;   // sprecava da promena jednog filtera pokrene ostale
        private int _ukupnoKorisnika = 0;

        private bool _gotovo = false;
        private bool _spremno = false;

        public FrmAdmin()
        {
            InitializeComponent();

            // login otvara ovu formu samo za admina, ovo je dodatna zastita
            if (Sesija.Uloga != "admin")
            {
                Load += (s, e) => Close();
                return;
            }

            Inicijalizuj();
        }

        // prazne metode, samo da Designer.cs ne baca gresku ako ih jos pominje
        private void FrmAdmin_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }

        private void Inicijalizuj()
        {
            if (_gotovo) return;
            _gotovo = true;

            IzgradiIzgled();
            UcitajKategorije();
            _spremno = true;
            Prikazi(0);
            OsveziSve();
        }

        // ------------------------------------------------------------------
        // IZGLED
        // ------------------------------------------------------------------

        private void IzgradiIzgled()
        {
            Text = "Biblioteka - Administracija";
            ClientSize = new Size(1200, 740);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10f);
            BackColor = Krem;

            var pnlSadrzaj = new Panel { Dock = DockStyle.Fill, BackColor = Krem };
            var pnlSide = new Panel { Dock = DockStyle.Left, Width = 200, BackColor = Navy };
            Controls.Add(pnlSadrzaj);
            Controls.Add(pnlSide);

            IzgradiSidebar(pnlSide);
            IzgradiZaglavlje(pnlSadrzaj);

            var pnlStranice = new Panel { Location = new Point(0, 110), Size = new Size(1000, 630), BackColor = Krem };
            pnlSadrzaj.Controls.Add(pnlStranice);

            for (int i = 0; i < _stranice.Length; i++)
            {
                _stranice[i] = new Panel { Dock = DockStyle.Fill, BackColor = Krem, Visible = false };
                pnlStranice.Controls.Add(_stranice[i]);
            }

            IzgradiPocetnu(_stranice[0]);
            IzgradiKorisnike(_stranice[1]);
            IzgradiKnjige(_stranice[2]);
            IzgradiPozajmice(_stranice[3]);
            IzgradiZahteve(_stranice[4]);
            IzgradiIzvestaj(_stranice[5]);
        }

        private void IzgradiSidebar(Panel pnlSide)
        {
            pnlSide.Controls.Add(new Label
            {
                Text = "BIBLIOTEKA",
                ForeColor = Zlatna,
                Font = new Font("Georgia", 15f, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 36),
                Size = new Size(200, 40)
            });
            pnlSide.Controls.Add(new Panel { BackColor = Zlatna, Location = new Point(36, 82), Size = new Size(128, 2) });

            string[] imena = { "Početna", "Korisnici", "Knjige", "Pozajmice", "Zahtevi", "Izveštaj" };
            string[] glifovi = { "\uE80F", "\uE716", "\uE8F1", "\uE8AB", "\uE715", "\uE9D2" };

            for (int i = 0; i < imena.Length; i++)
            {
                int idx = i;
                _nav[i] = new NavButton
                {
                    Glyph = glifovi[i],
                    Text = imena[i],
                    Location = new Point(12, 120 + i * 54),
                    Size = new Size(176, 44)
                };
                _nav[i].Click += (s, e) => { Prikazi(idx); OsveziSve(); };
                pnlSide.Controls.Add(_nav[i]);
            }

            _navOdjava = new NavButton
            {
                Glyph = "\uE7E8",
                Text = "Odjava",
                Location = new Point(12, 676),
                Size = new Size(176, 44),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            _navOdjava.Click += Odjava;
            pnlSide.Controls.Add(_navOdjava);
        }

        private void IzgradiZaglavlje(Panel pnlSadrzaj)
        {
            var pnlHeader = new RoundedPanel
            {
                BackColor = Krem,
                FillColor = Navy,
                Radius = 14,
                Location = new Point(20, 18),
                Size = new Size(960, 80)
            };

            pnlHeader.Controls.Add(new Label
            {
                Text = "\uE77B",
                Font = new Font("Segoe MDL2 Assets", 30f),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(22, 16)
            });
            pnlHeader.Controls.Add(new Panel { BackColor = Color.FromArgb(70, 92, 128), Location = new Point(84, 16), Size = new Size(1, 48) });

            _lblPozdrav = new Label
            {
                Text = "Dobrodošao, " + Sesija.Ime + "!",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(98, 8)
            };
            pnlHeader.Controls.Add(_lblPozdrav);

            pnlHeader.Controls.Add(new Label
            {
                Text = "Upravljajte bibliotekom na jednostavan način.",
                Font = new Font("Segoe UI", 11f),
                ForeColor = Color.FromArgb(200, 210, 225),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(100, 46)
            });

            pnlHeader.Controls.Add(new Label
            {
                Text = "\uE787",
                Font = new Font("Segoe MDL2 Assets", 14f),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(790, 14)
            });
            _lblDatum = new Label
            {
                Font = new Font("Segoe UI", 12f),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(822, 12)
            };
            pnlHeader.Controls.Add(_lblDatum);

            pnlHeader.Controls.Add(new Label
            {
                Text = "\uE121",
                Font = new Font("Segoe MDL2 Assets", 14f),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(790, 44)
            });
            _lblVreme = new Label
            {
                Font = new Font("Segoe UI", 12f),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(822, 42)
            };
            pnlHeader.Controls.Add(_lblVreme);

            pnlSadrzaj.Controls.Add(pnlHeader);

            _sat = new Timer { Interval = 1000 };
            _sat.Tick += (s, e) => AzurirajSat();
            AzurirajSat();
            _sat.Start();
            FormClosed += (s, e) => { _sat.Stop(); _sat.Dispose(); };
        }

        private void AzurirajSat()
        {
            DateTime sada = DateTime.Now;
            _lblDatum.Text = sada.ToString("dd.MM.yyyy.");
            _lblVreme.Text = sada.ToString("HH:mm");
        }

        private void IzgradiPocetnu(Panel p)
        {
            _valKnjiga = NapraviStatKarticu(p, 20, "\uE8F1", "Ukupno knjiga", Navy);
            _valKorisnika = NapraviStatKarticu(p, 264, "\uE716", "Ukupno korisnika", Navy);
            _valAktivne = NapraviStatKarticu(p, 508, "\uE8AB", "Aktivne pozajmice", Navy);
            _valKasnjenja = NapraviStatKarticu(p, 752, "\uE783", "Kašnjenja", Crvena);

            // Stanje knjiga
            var kStanje = NapraviKarticu(p, 20, 100, 440, 250, "\uE8F1", "Stanje knjiga", null);
            _donut = new DonutPanel { Location = new Point(20, 52), Size = new Size(180, 180), BackColor = KarticaBoja };
            kStanje.Controls.Add(_donut);

            _lblDostupne = NapraviLegendu(kStanje, 76, "Dostupne", Navy);
            _lblPozajmljene = NapraviLegendu(kStanje, 110, "Pozajmljene", Zlatna);
            _lblKasnjenjaLeg = NapraviLegendu(kStanje, 144, "Kašnjenja", Crvena);

            kStanje.Controls.Add(new Panel { BackColor = Okvir, Location = new Point(232, 184), Size = new Size(188, 1) });
            kStanje.Controls.Add(new Label
            {
                Text = "Ukupno:",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(250, 196)
            });
            _lblUkupno = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(70, 22),
                Location = new Point(350, 195)
            };
            kStanje.Controls.Add(_lblUkupno);

            // Poslednje pozajmice
            var kPoz = NapraviKarticu(p, 476, 100, 504, 250, "\uE121", "Poslednje pozajmice",
                () => { _chkAktivne.Checked = false; Prikazi(3); });
            _gridPoslednje = NapraviGrid(12, 48, 480, 190, true);
            kPoz.Controls.Add(_gridPoslednje);

            // Korisnici biblioteke
            var kKor = NapraviKarticu(p, 20, 366, 470, 250, "\uE716", "Korisnici biblioteke", () => Prikazi(1));
            _gridKorisniciMali = NapraviGrid(12, 48, 446, 190, true);
            kKor.Controls.Add(_gridKorisniciMali);

            // Najtrazenije knjige
            var kTop = NapraviKarticu(p, 506, 366, 474, 250, "\uE734", "Najtraženije knjige", () => Prikazi(2));
            _barovi = new BarListPanel { Location = new Point(12, 48), Size = new Size(450, 190), BackColor = KarticaBoja };
            kTop.Controls.Add(_barovi);
        }

        private void IzgradiKorisnike(Panel p)
        {
            // traka sa pretragom i filterima
            var traka = new RoundedPanel
            {
                BackColor = Krem,
                FillColor = KarticaBoja,
                BorderColor = Okvir,
                Radius = 12,
                Location = new Point(20, 0),
                Size = new Size(960, 56)
            };

            traka.Controls.Add(new Label
            {
                Text = "\uE721",
                Font = new Font("Segoe MDL2 Assets", 15f),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(16, 15)
            });

            // 1) tekstualna pretraga (ime, prezime ili email), filtrira dok kucas
            _txtKorPretraga = new TextBox
            {
                Font = new Font("Segoe UI", 11f),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(48, 13),
                Width = 220
            };
            _txtKorPretraga.TextChanged += (s, e) => PrimeniFilter(true);
            traka.Controls.Add(_txtKorPretraga);
            _txtKorPretraga.HandleCreated += (s, a) => _txtKorPretraga.SetPlaceholder("Ime, prezime ili email...");

            // 2) padajuca lista svih korisnika, izbor prikazuje samo tog korisnika
            _cmbKorisnik = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11f),
                Location = new Point(280, 13),
                Width = 250,
                DropDownWidth = 380
            };
            _cmbKorisnik.SelectionChangeCommitted += (s, e) => KorisnikIzabran();
            traka.Controls.Add(_cmbKorisnik);

            // 3) filter po ulozi
            _cmbUloga = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11f),
                Location = new Point(542, 13),
                Width = 120
            };
            _cmbUloga.Items.AddRange(new object[] { "Sve uloge", "korisnik", "admin" });
            _cmbUloga.SelectedIndex = 0;
            _cmbUloga.SelectionChangeCommitted += (s, e) => PrimeniFilter(true);
            traka.Controls.Add(_cmbUloga);

            // 4) samo korisnici kojima je pozajmljivanje blokirano
            _chkBlokirani = new CheckBox
            {
                Text = "Samo blokirani",
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                Location = new Point(676, 17)
            };
            _chkBlokirani.CheckedChanged += (s, e) => PrimeniFilter(true);
            traka.Controls.Add(_chkBlokirani);

            var lnkReset = new LinkLabel
            {
                Text = "Poništi filtere",
                AutoSize = false,
                Size = new Size(110, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(836, 15),
                LinkColor = Color.FromArgb(11, 80, 160),
                ActiveLinkColor = Navy,
                VisitedLinkColor = Color.FromArgb(11, 80, 160),
                LinkBehavior = LinkBehavior.HoverUnderline,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10f)
            };
            lnkReset.LinkClicked += (s, e) => ResetujFiltere();
            traka.Controls.Add(lnkReset);

            p.Controls.Add(traka);

            _lblBrojKorisnika = new Label
            {
                Font = new Font("Segoe UI", 10f),
                ForeColor = Siva,
                AutoSize = true,
                Location = new Point(24, 64)
            };
            p.Controls.Add(_lblBrojKorisnika);

            p.Controls.Add(new Label
            {
                Text = "Dvoklik na korisnika otvara njegovu istoriju pozajmica",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Siva,
                AutoSize = true,
                Location = new Point(630, 65)
            });

            _gridKorisnici = NapraviGrid(20, 88, 960, 528, false);
            _gridKorisnici.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                OtvoriIstoriju(Convert.ToInt32(_gridKorisnici.Rows[e.RowIndex].Cells["id"].Value));
            };
            p.Controls.Add(_gridKorisnici);
        }

        private void IzgradiKnjige(Panel p)
        {
            var forma = new RoundedPanel
            {
                BackColor = Krem,
                FillColor = KarticaBoja,
                BorderColor = Okvir,
                Radius = 12,
                Location = new Point(20, 0),
                Size = new Size(960, 104)
            };

            forma.Controls.Add(new Label
            {
                Text = "Dodaj novu knjigu",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(16, 8)
            });

            Natpis(forma, "Naslov", 16, 36);
            Natpis(forma, "Autor", 258, 36);
            Natpis(forma, "Godina", 440, 36);
            Natpis(forma, "Količina", 532, 36);
            Natpis(forma, "Kategorija", 614, 36);

            _txtNaslov = new TextBox { Font = new Font("Segoe UI", 11f), Location = new Point(16, 58), Width = 230 };
            _txtAutor = new TextBox { Font = new Font("Segoe UI", 11f), Location = new Point(258, 58), Width = 170 };
            _numGodina = new NumericUpDown
            {
                Font = new Font("Segoe UI", 11f),
                Location = new Point(440, 58),
                Width = 80,
                Minimum = 1000,
                Maximum = 2100,
                Value = 2020
            };
            _numKolicina = new NumericUpDown
            {
                Font = new Font("Segoe UI", 11f),
                Location = new Point(532, 58),
                Width = 70,
                Minimum = 1,
                Maximum = 1000,
                Value = 1
            };
            _cmbKategorija = new ComboBox
            {
                Font = new Font("Segoe UI", 11f),
                Location = new Point(614, 58),
                Width = 160,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var btnDodaj = new RoundedButton
            {
                Text = "Dodaj knjigu",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.White,
                FillColor = Navy,
                HoverColor = Color.FromArgb(35, 60, 105),
                Location = new Point(786, 54),
                Size = new Size(158, 38),
                Radius = 10
            };
            btnDodaj.Click += DodajKnjigu;

            forma.Controls.Add(_txtNaslov);
            forma.Controls.Add(_txtAutor);
            forma.Controls.Add(_numGodina);
            forma.Controls.Add(_numKolicina);
            forma.Controls.Add(_cmbKategorija);
            forma.Controls.Add(btnDodaj);
            p.Controls.Add(forma);

            _gridKnjige = NapraviGrid(20, 116, 960, 500, false);
            p.Controls.Add(_gridKnjige);
        }

        private void IzgradiPozajmice(Panel p)
        {
            _chkAktivne = new CheckBox
            {
                Text = "Samo aktivne pozajmice",
                Checked = true,
                AutoSize = true,
                Font = new Font("Segoe UI", 11f),
                ForeColor = Tamna,
                Location = new Point(20, 10)
            };
            _chkAktivne.CheckedChanged += (s, e) =>
            {
                if (!_spremno) return;
                try { UcitajPozajmice(); }
                catch (MySqlException ex) { MessageBox.Show("Greška sa bazom: " + ex.Message); }
            };
            p.Controls.Add(_chkAktivne);

            p.Controls.Add(new Label
            {
                Text = "Dvoklik na red: istorija korisnika",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Siva,
                AutoSize = true,
                Location = new Point(236, 14)
            });

            // istorija pozajmica korisnika iz izabranog reda
            var btnIstorija = new RoundedButton
            {
                Text = "Istorija korisnika",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Navy,
                FillColor = Color.FromArgb(253, 252, 250),
                HoverColor = Color.FromArgb(232, 236, 244),
                BorderColor = Navy,
                BorderWidth = 2,
                Location = new Point(484, 0),
                Size = new Size(240, 40),
                Radius = 10
            };
            btnIstorija.Click += (s, e) =>
            {
                if (_gridPozajmice.CurrentRow == null)
                {
                    MessageBox.Show("Izaberi pozajmicu iz tabele.");
                    return;
                }
                OtvoriIstoriju(Convert.ToInt32(_gridPozajmice.CurrentRow.Cells["KorisnikId"].Value));
            };
            p.Controls.Add(btnIstorija);

            var btnVrati = new RoundedButton
            {
                Text = "Označi kao vraćeno",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Navy,
                FillColor = Zlatna,
                HoverColor = Color.FromArgb(214, 168, 86),
                Location = new Point(740, 0),
                Size = new Size(240, 40),
                Radius = 10
            };
            btnVrati.Click += VratiKnjigu;
            p.Controls.Add(btnVrati);

            _gridPozajmice = NapraviGrid(20, 52, 960, 564, false);
            _gridPozajmice.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                OtvoriIstoriju(Convert.ToInt32(_gridPozajmice.Rows[e.RowIndex].Cells["KorisnikId"].Value));
            };
            p.Controls.Add(_gridPozajmice);
        }

        private void IzgradiZahteve(Panel p)
        {
            _chkCekanje = new CheckBox
            {
                Text = "Samo zahtevi na čekanju",
                Checked = true,
                AutoSize = true,
                Font = new Font("Segoe UI", 11f),
                ForeColor = Tamna,
                Location = new Point(20, 10)
            };
            _chkCekanje.CheckedChanged += (s, e) =>
            {
                if (!_spremno) return;
                try { UcitajZahteve(); }
                catch (MySqlException ex) { MessageBox.Show("Greška sa bazom: " + ex.Message); }
            };
            p.Controls.Add(_chkCekanje);

            var btnOdobri = new RoundedButton
            {
                Text = "Odobri",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.White,
                FillColor = Navy,
                HoverColor = Color.FromArgb(35, 60, 105),
                Location = new Point(668, 0),
                Size = new Size(150, 40),
                Radius = 10
            };
            btnOdobri.Click += (s, e) => ObradiZahtev("odobren");
            p.Controls.Add(btnOdobri);

            var btnOdbij = new RoundedButton
            {
                Text = "Odbij",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Navy,
                FillColor = Color.FromArgb(253, 252, 250),
                HoverColor = Color.FromArgb(232, 236, 244),
                BorderColor = Navy,
                BorderWidth = 2,
                Location = new Point(830, 0),
                Size = new Size(150, 40),
                Radius = 10
            };
            btnOdbij.Click += (s, e) => ObradiZahtev("odbijen");
            p.Controls.Add(btnOdbij);

            _gridZahtevi = NapraviGrid(20, 52, 960, 564, false);
            p.Controls.Add(_gridZahtevi);
        }

        private void IzgradiIzvestaj(Panel p)
        {
            var traka = new RoundedPanel
            {
                BackColor = Krem,
                FillColor = KarticaBoja,
                BorderColor = Okvir,
                Radius = 12,
                Location = new Point(20, 0),
                Size = new Size(960, 62)
            };

            traka.Controls.Add(new Label
            {
                Text = "Period:",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(12, 21)
            });

            string[] periodi = { "1 mesec", "3 meseca", "6 meseci", "1 godina" };
            int[] meseci = { 1, 3, 6, 12 };
            for (int i = 0; i < periodi.Length; i++)
            {
                int indeks = i;
                var dugme = new RoundedButton
                {
                    Text = periodi[i],
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    ForeColor = i == _izabraniBrziPeriod ? Color.White : Navy,
                    FillColor = i == _izabraniBrziPeriod ? Navy : Color.FromArgb(253, 252, 250),
                    HoverColor = Color.FromArgb(232, 236, 244),
                    BorderColor = Navy,
                    BorderWidth = 1,
                    Location = new Point(76 + i * 78, 12),
                    Size = new Size(72, 38),
                    Radius = 8
                };
                dugme.Click += (s, e) => PrimeniBrziPeriod(indeks, meseci[indeks]);
                _dugmiciPerioda.Add(dugme);
                traka.Controls.Add(dugme);
            }

            traka.Controls.Add(new Label
            {
                Text = "Od:",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(394, 22)
            });
            _datumOdIzvestaja = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy.",
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(424, 15),
                Width = 112,
                MaxDate = DateTime.Today,
                Value = DateTime.Today.AddYears(-1)
            };
            traka.Controls.Add(_datumOdIzvestaja);

            traka.Controls.Add(new Label
            {
                Text = "Do:",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(544, 22)
            });
            _datumDoIzvestaja = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy.",
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(574, 15),
                Width = 112,
                MaxDate = DateTime.Today,
                Value = DateTime.Today
            };
            traka.Controls.Add(_datumDoIzvestaja);

            var btnPrikazi = new RoundedButton
            {
                Text = "Prikaži izveštaj",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.White,
                FillColor = Navy,
                HoverColor = Color.FromArgb(35, 60, 105),
                Location = new Point(704, 12),
                Size = new Size(238, 38),
                Radius = 9
            };
            btnPrikazi.Click += (s, e) =>
            {
                if (_datumOdIzvestaja.Value.Date > _datumDoIzvestaja.Value.Date)
                {
                    MessageBox.Show("Početni datum ne može biti nakon završnog datuma.",
                        "Neispravan period", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                OznaciBrziPeriod(-1);
                UcitajIzvestaj();
            };
            traka.Controls.Add(btnPrikazi);
            p.Controls.Add(traka);

            _lblUkupnoIzvestaj = NapraviStatKarticu(p, 20, "\uE8A5", "Ukupno pozajmica", Navy, 72);
            _lblVracenoIzvestaj = NapraviStatKarticu(p, 264, "\uE73E", "Vraćene knjige", Color.FromArgb(40, 130, 80), 72);
            _lblAktivnoIzvestaj = NapraviStatKarticu(p, 508, "\uE8AB", "Aktivne pozajmice", Zlatna, 72);
            _lblKasniIzvestaj = NapraviStatKarticu(p, 752, "\uE783", "Kašnjenja", Crvena, 72);

            _grafikPozajmica = new ReportChartPanel
            {
                Location = new Point(20, 168),
                Size = new Size(580, 252),
                BackColor = KarticaBoja,
                ChartTitle = "Kretanje broja pozajmica"
            };
            _grafikKnjiga = new ReportChartPanel
            {
                Location = new Point(616, 168),
                Size = new Size(364, 252),
                BackColor = KarticaBoja,
                ChartTitle = "Najtraženije knjige",
                HorizontalBars = true
            };
            p.Controls.Add(_grafikPozajmica);
            p.Controls.Add(_grafikKnjiga);

            var rezime = new RoundedPanel
            {
                BackColor = Krem,
                FillColor = KarticaBoja,
                BorderColor = Okvir,
                Radius = 12,
                Location = new Point(20, 434),
                Size = new Size(960, 170)
            };
            rezime.Controls.Add(new Label
            {
                Text = "Pokazatelji rada biblioteke",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(18, 12)
            });
            _lblStopaVracanja = NapraviPokazatelj(rezime, 22, 60, "Stopa vraćanja", "0%");
            _lblStopaKasnjenja = NapraviPokazatelj(rezime, 330, 60, "Udeo pozajmica sa kašnjenjem", "0%");
            _lblProsekMesecno = NapraviPokazatelj(rezime, 650, 60, "Prosek pozajmica mesečno", "0");
            rezime.Controls.Add(new Label
            {
                Text = "Podaci se računaju na osnovu datuma pozajmice i evidentiranog datuma vraćanja.",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Siva,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(22, 137)
            });
            p.Controls.Add(rezime);
        }

        private void OznaciBrziPeriod(int indeks)
        {
            _izabraniBrziPeriod = indeks;
            for (int i = 0; i < _dugmiciPerioda.Count; i++)
            {
                bool aktivan = i == indeks;
                _dugmiciPerioda[i].FillColor = aktivan ? Navy : Color.FromArgb(253, 252, 250);
                _dugmiciPerioda[i].ForeColor = aktivan ? Color.White : Navy;
                _dugmiciPerioda[i].Invalidate();
            }
        }

        private void PrimeniBrziPeriod(int indeks, int brojMeseci)
        {
            DateTime danas = DateTime.Today;
            _datumDoIzvestaja.Value = danas;
            _datumOdIzvestaja.Value = danas.AddMonths(-brojMeseci);
            OznaciBrziPeriod(indeks);
            UcitajIzvestaj();
        }

        private Label NapraviPokazatelj(Control roditelj, int x, int y, string naslov, string pocetnaVrednost)
        {
            roditelj.Controls.Add(new Label
            {
                Text = naslov,
                Font = new Font("Segoe UI", 10f),
                ForeColor = Siva,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(x, y)
            });
            var vrednost = new Label
            {
                Text = pocetnaVrednost,
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Navy,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(x, y + 28)
            };
            roditelj.Controls.Add(vrednost);
            return vrednost;
        }

        // ------------------------------------------------------------------
        // POMOCNE METODE ZA IZGLED
        // ------------------------------------------------------------------

        private Label NapraviStatKarticu(Panel roditelj, int x, string glyph, string naslov, Color bojaIkone, int y = 0)
        {
            var k = new RoundedPanel
            {
                BackColor = Krem,
                FillColor = KarticaBoja,
                BorderColor = Okvir,
                Radius = 12,
                Location = new Point(x, y),
                Size = new Size(228, 84)
            };
            k.Controls.Add(new Label
            {
                Text = glyph,
                Font = new Font("Segoe MDL2 Assets", 28f),
                ForeColor = bojaIkone,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(14, 20)
            });
            k.Controls.Add(new Label
            {
                Text = naslov,
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Siva,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(72, 12)
            });
            var vrednost = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(70, 34)
            };
            k.Controls.Add(vrednost);
            roditelj.Controls.Add(k);
            return vrednost;
        }

        private RoundedPanel NapraviKarticu(Panel roditelj, int x, int y, int w, int h, string glyph, string naslov, Action naPrikaziSve)
        {
            var k = new RoundedPanel
            {
                BackColor = Krem,
                FillColor = KarticaBoja,
                BorderColor = Okvir,
                Radius = 12,
                Location = new Point(x, y),
                Size = new Size(w, h)
            };
            k.Controls.Add(new Label
            {
                Text = glyph,
                Font = new Font("Segoe MDL2 Assets", 14f),
                ForeColor = Navy,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(14, 12)
            });
            k.Controls.Add(new Label
            {
                Text = naslov,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(44, 10)
            });

            if (naPrikaziSve != null)
            {
                var link = new LinkLabel
                {
                    Text = "Prikaži sve →",
                    AutoSize = false,
                    Size = new Size(110, 24),
                    TextAlign = ContentAlignment.MiddleRight,
                    Location = new Point(w - 124, 10),
                    LinkColor = Color.FromArgb(11, 80, 160),
                    ActiveLinkColor = Navy,
                    VisitedLinkColor = Color.FromArgb(11, 80, 160),
                    LinkBehavior = LinkBehavior.HoverUnderline,
                    BackColor = Color.Transparent,
                    Font = new Font("Segoe UI", 10f)
                };
                link.LinkClicked += (s, e) => naPrikaziSve();
                k.Controls.Add(link);
            }

            roditelj.Controls.Add(k);
            return k;
        }

        private Label NapraviLegendu(RoundedPanel kartica, int y, string naziv, Color boja)
        {
            kartica.Controls.Add(new Label
            {
                Text = "●",
                ForeColor = boja,
                Font = new Font("Segoe UI", 12f),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(226, y - 3)
            });
            kartica.Controls.Add(new Label
            {
                Text = naziv,
                Font = new Font("Segoe UI", 11f),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(250, y)
            });
            var v = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Tamna,
                BackColor = Color.Transparent,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(70, 22),
                Location = new Point(350, y - 1)
            };
            kartica.Controls.Add(v);
            return v;
        }

        private void Natpis(Control roditelj, string tekst, int x, int y)
        {
            roditelj.Controls.Add(new Label
            {
                Text = tekst,
                Font = new Font("Segoe UI", 9f),
                ForeColor = Siva,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(x, y)
            });
        }

        // mala = true: tabela za male kartice na pocetnoj (bez skrolbara i bez oznacenog reda)
        private DataGridView NapraviGrid(int x, int y, int w, int h, bool mala)
        {
            var g = new DataGridView
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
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
                ColumnHeadersHeight = mala ? 30 : 36
            };

            Color zaglavlje = Color.FromArgb(221, 227, 238);
            g.ColumnHeadersDefaultCellStyle.BackColor = zaglavlje;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Tamna;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = zaglavlje;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", mala ? 10f : 11f, FontStyle.Bold);
            g.DefaultCellStyle.Font = new Font("Segoe UI", mala ? 10f : 11f);
            g.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.RowTemplate.Height = mala ? 30 : 34;

            if (mala)
            {
                g.ScrollBars = ScrollBars.None;
                g.TabStop = false;
                g.DefaultCellStyle.SelectionBackColor = Color.White;
                g.DefaultCellStyle.SelectionForeColor = Tamna;
            }
            else
            {
                g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(11, 107, 211);
                g.DefaultCellStyle.SelectionForeColor = Color.White;
            }

            return g;
        }

        private static void Datumi(DataGridView g, params string[] kolone)
        {
            foreach (string k in kolone)
                g.Columns[k].DefaultCellStyle.Format = "dd.MM.yyyy.";
        }

        // parovi: ime kolone, zeljeni naslov
        private static void Naslovi(DataGridView g, params string[] parovi)
        {
            for (int i = 0; i + 1 < parovi.Length; i += 2)
                g.Columns[parovi[i]].HeaderText = parovi[i + 1];
        }

        // parovi: ime kolone, tezina (sirina) kolone
        private static void Tezine(DataGridView g, params object[] parovi)
        {
            for (int i = 0; i + 1 < parovi.Length; i += 2)
                g.Columns[(string)parovi[i]].FillWeight = Convert.ToSingle(parovi[i + 1]);
        }

        private static void SakrijId(DataGridView g)
        {
            if (g.Columns.Contains("id")) g.Columns["id"].Visible = false;
        }

        private void Prikazi(int idx)
        {
            for (int i = 0; i < _stranice.Length; i++)
            {
                _stranice[i].Visible = (i == idx);
                _nav[i].Aktivan = (i == idx);
            }
        }

        // otvara prozor sa istorijom pozajmica jednog korisnika
        private void OtvoriIstoriju(int korisnikId)
        {
            using (var f = new FrmIstorijaKorisnika(korisnikId))
                f.ShowDialog(this);
        }

        // ------------------------------------------------------------------
        // BAZA
        // ------------------------------------------------------------------

        private DataTable Upit(string sql, params MySqlParameter[] parametri)
        {
            var dt = new DataTable();
            using (var conn = new MySqlConnection(Db.ConnStr))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parametri);
                new MySqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        private void OsveziSve()
        {
            if (!_spremno) return;

            try
            {
                UcitajPocetnu();
                UcitajKorisnike();
                UcitajKnjige();
                UcitajPozajmice();
                UcitajZahteve();
                UcitajIzvestaj();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Greška sa bazom: " + ex.Message);
            }
        }

        private void UcitajIzvestaj()
        {
            if (!_spremno || _datumOdIzvestaja == null || _datumDoIzvestaja == null) return;

            try
            {
                DateTime od = _datumOdIzvestaja.Value.Date;
                DateTime doDatuma = _datumDoIzvestaja.Value.Date;
                if (od > doDatuma) return;

                DataRow zbir = Upit(@"
                    SELECT COUNT(*) AS ukupno,
                           COALESCE(SUM(CASE WHEN datum_vracanja IS NOT NULL THEN 1 ELSE 0 END), 0) AS vraceno,
                           COALESCE(SUM(CASE WHEN datum_vracanja IS NULL THEN 1 ELSE 0 END), 0) AS aktivno,
                           COALESCE(SUM(CASE WHEN (datum_vracanja IS NOT NULL AND datum_vracanja > rok_vracanja)
                                     OR (datum_vracanja IS NULL AND rok_vracanja < CURDATE())
                                    THEN 1 ELSE 0 END), 0) AS kasni
                    FROM pozajmice
                    WHERE datum_pozajmice >= @od AND datum_pozajmice < DATE_ADD(@do, INTERVAL 1 DAY)",
                    new MySqlParameter("@od", od),
                    new MySqlParameter("@do", doDatuma)).Rows[0];

                int ukupno = Convert.ToInt32(zbir["ukupno"]);
                int vraceno = Convert.ToInt32(zbir["vraceno"]);
                int aktivno = Convert.ToInt32(zbir["aktivno"]);
                int kasni = Convert.ToInt32(zbir["kasni"]);

                _lblUkupnoIzvestaj.Text = ukupno.ToString("N0");
                _lblVracenoIzvestaj.Text = vraceno.ToString("N0");
                _lblAktivnoIzvestaj.Text = aktivno.ToString("N0");
                _lblKasniIzvestaj.Text = kasni.ToString("N0");

                double stopaVracanja = ukupno == 0 ? 0 : 100.0 * vraceno / ukupno;
                double stopaKasnjenja = ukupno == 0 ? 0 : 100.0 * kasni / ukupno;
                double meseci = Math.Max(1, (doDatuma - od).TotalDays / 30.4375 + 1.0 / 30.4375);
                _lblStopaVracanja.Text = stopaVracanja.ToString("0.0") + "%";
                _lblStopaKasnjenja.Text = stopaKasnjenja.ToString("0.0") + "%";
                _lblProsekMesecno.Text = (ukupno / meseci).ToString("0.0");

                // Za izabrane periode prikazujemo mesečni trend.
                string format = "%Y-%m";
                DataTable trend = Upit(@"
                    SELECT DATE_FORMAT(datum_pozajmice, @format) AS period, COUNT(*) AS broj
                    FROM pozajmice
                    WHERE datum_pozajmice >= @od AND datum_pozajmice < DATE_ADD(@do, INTERVAL 1 DAY)
                    GROUP BY DATE_FORMAT(datum_pozajmice, @format)
                    ORDER BY period",
                    new MySqlParameter("@format", format),
                    new MySqlParameter("@od", od),
                    new MySqlParameter("@do", doDatuma));

                var mapa = new Dictionary<string, int>();
                foreach (DataRow red in trend.Rows)
                    mapa[Convert.ToString(red["period"])] = Convert.ToInt32(red["broj"]);

                var oznake = new List<string>();
                var brojevi = new List<int>();
                DateTime mesec = new DateTime(od.Year, od.Month, 1);
                DateTime poslednji = new DateTime(doDatuma.Year, doDatuma.Month, 1);
                while (mesec <= poslednji)
                {
                    string kljuc = mesec.ToString("yyyy-MM");
                    oznake.Add(mesec.ToString("MM/yy"));
                    brojevi.Add(mapa.ContainsKey(kljuc) ? mapa[kljuc] : 0);
                    mesec = mesec.AddMonths(1);
                }
                _grafikPozajmica.Postavi(oznake, brojevi, false);

                DataTable top = Upit(@"
                    SELECT k.naslov AS naslov, COUNT(p.id) AS broj
                    FROM pozajmice p
                    JOIN knjige k ON k.id = p.knjiga_id
                    WHERE p.datum_pozajmice >= @od AND p.datum_pozajmice < DATE_ADD(@do, INTERVAL 1 DAY)
                    GROUP BY k.id, k.naslov
                    ORDER BY broj DESC, k.naslov
                    LIMIT 7",
                    new MySqlParameter("@od", od),
                    new MySqlParameter("@do", doDatuma));

                var naslovi = new List<string>();
                var pozajmice = new List<int>();
                foreach (DataRow red in top.Rows)
                {
                    naslovi.Add(Convert.ToString(red["naslov"]));
                    pozajmice.Add(Convert.ToInt32(red["broj"]));
                }
                _grafikKnjiga.Postavi(naslovi, pozajmice, true);
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Greška pri učitavanju izveštaja: " + ex.Message);
            }
        }

        private void UcitajKategorije()
        {
            try
            {
                _cmbKategorija.DisplayMember = "naziv";
                _cmbKategorija.ValueMember = "id";
                _cmbKategorija.DataSource = Upit("SELECT id, naziv FROM kategorije ORDER BY naziv");
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Greška sa bazom: " + ex.Message);
            }
        }

        private void UcitajPocetnu()
        {
            DataRow s = Upit(@"
                SELECT
                  (SELECT COALESCE(SUM(kolicina), 0) FROM knjige) AS knjige,
                  (SELECT COUNT(*) FROM korisnici WHERE uloga = 'korisnik') AS korisnici,
                  (SELECT COUNT(*) FROM pozajmice WHERE datum_vracanja IS NULL) AS aktivne,
                  (SELECT COUNT(*) FROM pozajmice
                     WHERE datum_vracanja IS NULL AND rok_vracanja < CURDATE()) AS kasnjenja").Rows[0];

            int ukupnoKnjiga = Convert.ToInt32(s["knjige"]);
            int korisnika = Convert.ToInt32(s["korisnici"]);
            int aktivne = Convert.ToInt32(s["aktivne"]);
            int kasnjenja = Convert.ToInt32(s["kasnjenja"]);

            int dostupne = Math.Max(0, ukupnoKnjiga - aktivne);
            int uRoku = Math.Max(0, aktivne - kasnjenja);

            _valKnjiga.Text = ukupnoKnjiga.ToString("N0");
            _valKorisnika.Text = korisnika.ToString("N0");
            _valAktivne.Text = aktivne.ToString("N0");
            _valKasnjenja.Text = kasnjenja.ToString("N0");

            _lblDostupne.Text = dostupne.ToString("N0");
            _lblPozajmljene.Text = uRoku.ToString("N0");
            _lblKasnjenjaLeg.Text = kasnjenja.ToString("N0");
            _lblUkupno.Text = ukupnoKnjiga.ToString("N0");
            _donut.Postavi(dostupne, uRoku, kasnjenja);

            // poslednje pozajmice
            _gridPoslednje.DataSource = Upit(@"
                SELECT CONCAT(u.ime, ' ', u.prezime) AS Korisnik, k.naslov AS Knjiga,
                       p.datum_pozajmice AS Datum, p.rok_vracanja AS Rok
                FROM pozajmice p
                JOIN korisnici u ON u.id = p.korisnik_id
                JOIN knjige k ON k.id = p.knjiga_id
                ORDER BY p.datum_pozajmice DESC, p.id DESC
                LIMIT 5");
            Naslovi(_gridPoslednje, "Datum", "Datum pozajmice", "Rok", "Rok vraćanja");
            Datumi(_gridPoslednje, "Datum", "Rok");
            Tezine(_gridPoslednje, "Korisnik", 28, "Knjiga", 28, "Datum", 22, "Rok", 22);
            _gridPoslednje.ClearSelection();

            // najnoviji korisnici
            _gridKorisniciMali.DataSource = Upit(@"
                SELECT CONCAT(u.ime, ' ', u.prezime) AS Ime, u.email AS Email, COUNT(p.id) AS Pozajmljeno
                FROM korisnici u
                LEFT JOIN pozajmice p ON p.korisnik_id = u.id AND p.datum_vracanja IS NULL
                WHERE u.uloga = 'korisnik'
                GROUP BY u.id, u.ime, u.prezime, u.email, u.datum_registracije
                ORDER BY u.datum_registracije DESC
                LIMIT 5");
            Naslovi(_gridKorisniciMali, "Ime", "Ime i prezime");
            Tezine(_gridKorisniciMali, "Ime", 38, "Email", 42, "Pozajmljeno", 20);
            _gridKorisniciMali.ClearSelection();

            // najtrazenije knjige
            DataTable top = Upit(@"
                SELECT k.naslov AS naslov, COUNT(p.id) AS broj
                FROM knjige k
                JOIN pozajmice p ON p.knjiga_id = k.id
                GROUP BY k.id, k.naslov
                ORDER BY broj DESC, k.naslov
                LIMIT 5");
            var nazivi = new List<string>();
            var vrednosti = new List<int>();
            foreach (DataRow red in top.Rows)
            {
                nazivi.Add(red["naslov"].ToString());
                vrednosti.Add(Convert.ToInt32(red["broj"]));
            }
            _barovi.Postavi(nazivi, vrednosti);
        }

        private void UcitajKorisnike()
        {
            // 1) lista svih korisnika za padajuci meni, uz zadrzavanje trenutnog izbora
            int prethodni = _cmbKorisnik.SelectedValue == null ? 0 : Convert.ToInt32(_cmbKorisnik.SelectedValue);

            DataTable lista = Upit(@"
                SELECT id, CONCAT(prezime, ' ', ime, '  (', email, ')') AS naziv
                FROM korisnici
                ORDER BY prezime, ime");
            DataRow sve = lista.NewRow();
            sve["id"] = 0;
            sve["naziv"] = "Svi korisnici";
            lista.Rows.InsertAt(sve, 0);

            _filtriranje = true;
            _cmbKorisnik.DisplayMember = "naziv";
            _cmbKorisnik.ValueMember = "id";
            _cmbKorisnik.DataSource = lista;
            _cmbKorisnik.SelectedValue = prethodni;
            if (_cmbKorisnik.SelectedIndex < 0) _cmbKorisnik.SelectedIndex = 0;
            _filtriranje = false;

            _ukupnoKorisnika = lista.Rows.Count - 1;

            // 2) tabela po trenutnim filterima
            int izabraniId = Convert.ToInt32(_cmbKorisnik.SelectedValue);
            string tekst = _txtKorPretraga.Text.Trim();
            string uloga = _cmbUloga.SelectedIndex <= 0 ? "" : Convert.ToString(_cmbUloga.SelectedItem);

            _gridKorisnici.DataSource = Upit(@"
                SELECT u.id, u.ime AS Ime, u.prezime AS Prezime, u.email AS Email, u.uloga AS Uloga,
                       u.datum_registracije AS Registrovan,
                       COUNT(CASE WHEN p.datum_vracanja IS NULL THEN 1 END) AS Aktivne,
                       COUNT(CASE WHEN (p.datum_vracanja IS NOT NULL AND p.datum_vracanja > p.rok_vracanja)
                                    OR (p.datum_vracanja IS NULL AND p.rok_vracanja < CURDATE())
                                  THEN 1 END) AS Kasnjenja
                FROM korisnici u
                LEFT JOIN pozajmice p ON p.korisnik_id = u.id
                WHERE (@id = 0 OR u.id = @id)
                  AND (@q = '' OR u.ime LIKE @lk OR u.prezime LIKE @lk OR u.email LIKE @lk
                       OR CONCAT(u.ime, ' ', u.prezime) LIKE @lk OR CONCAT(u.prezime, ' ', u.ime) LIKE @lk)
                  AND (@uloga = '' OR u.uloga = @uloga)
                GROUP BY u.id, u.ime, u.prezime, u.email, u.uloga, u.datum_registracije
                HAVING (@blok = 0 OR Kasnjenja >= @max)
                ORDER BY u.prezime, u.ime",
                new MySqlParameter("@id", izabraniId),
                new MySqlParameter("@q", tekst),
                new MySqlParameter("@lk", "%" + tekst + "%"),
                new MySqlParameter("@uloga", uloga),
                new MySqlParameter("@blok", _chkBlokirani.Checked ? 1 : 0),
                new MySqlParameter("@max", FrmKorisnik.MaxKasnjenja));

            SakrijId(_gridKorisnici);
            Naslovi(_gridKorisnici, "Aktivne", "Pozajmljeno", "Kasnjenja", "Kašnjenja");
            Datumi(_gridKorisnici, "Registrovan");
            Tezine(_gridKorisnici, "Ime", 14, "Prezime", 16, "Email", 27, "Uloga", 10, "Registrovan", 12, "Aktivne", 11, "Kasnjenja", 10);
            _gridKorisnici.Columns["Aktivne"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _gridKorisnici.Columns["Aktivne"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _gridKorisnici.Columns["Kasnjenja"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _gridKorisnici.Columns["Kasnjenja"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // blokirani korisnici (5 ili vise kasnjenja) idu u crveno
            foreach (DataGridViewRow red in _gridKorisnici.Rows)
            {
                if (Convert.ToInt32(red.Cells["Kasnjenja"].Value) >= FrmKorisnik.MaxKasnjenja)
                {
                    red.DefaultCellStyle.BackColor = Color.MistyRose;
                    red.DefaultCellStyle.ForeColor = Color.Firebrick;
                }
            }

            _lblBrojKorisnika.Text = "Prikazano: " + _gridKorisnici.Rows.Count + " od " + _ukupnoKorisnika;
        }

        // promena teksta, uloge ili kvacice "samo blokirani"
        private void PrimeniFilter(bool resetujIzborKorisnika)
        {
            if (_filtriranje || !_spremno) return;

            // ako se kuca u pretrazi, izbor iz liste vise ne vazi
            if (resetujIzborKorisnika && _cmbKorisnik.Items.Count > 0)
            {
                _filtriranje = true;
                _cmbKorisnik.SelectedIndex = 0;
                _filtriranje = false;
            }

            try { UcitajKorisnike(); }
            catch (MySqlException ex) { MessageBox.Show("Greška sa bazom: " + ex.Message); }
        }

        // izbor jednog korisnika iz padajuce liste prikazuje samo njega
        private void KorisnikIzabran()
        {
            if (_cmbKorisnik.SelectedValue != null && Convert.ToInt32(_cmbKorisnik.SelectedValue) != 0)
            {
                _filtriranje = true;
                _txtKorPretraga.Clear();
                _cmbUloga.SelectedIndex = 0;
                _chkBlokirani.Checked = false;
                _filtriranje = false;
            }

            PrimeniFilter(false);
        }

        private void ResetujFiltere()
        {
            _filtriranje = true;
            _txtKorPretraga.Clear();
            _cmbUloga.SelectedIndex = 0;
            _chkBlokirani.Checked = false;
            if (_cmbKorisnik.Items.Count > 0) _cmbKorisnik.SelectedIndex = 0;
            _filtriranje = false;

            PrimeniFilter(false);
        }

        private void UcitajKnjige()
        {
            _gridKnjige.DataSource = Upit(@"
                SELECT k.id, k.naslov AS Naslov, k.autor AS Autor, k.godina_izdanja AS Godina,
                       c.naziv AS Kategorija, k.kolicina AS NaStanju, COUNT(p.id) AS Pozajmljeno,
                       k.kolicina - COUNT(p.id) AS Dostupno
                FROM knjige k
                JOIN kategorije c ON c.id = k.kategorija_id
                LEFT JOIN pozajmice p ON p.knjiga_id = k.id AND p.datum_vracanja IS NULL
                GROUP BY k.id, k.naslov, k.autor, k.godina_izdanja, c.naziv, k.kolicina
                ORDER BY k.naslov");
            SakrijId(_gridKnjige);
            Naslovi(_gridKnjige, "NaStanju", "Na stanju");
            Tezine(_gridKnjige, "Naslov", 26, "Autor", 22, "Godina", 8, "Kategorija", 14, "NaStanju", 10, "Pozajmljeno", 10, "Dostupno", 10);

            // knjige kojih nema ni jedan slobodan primerak idu u crveno
            foreach (DataGridViewRow red in _gridKnjige.Rows)
            {
                if (Convert.ToInt32(red.Cells["Dostupno"].Value) == 0)
                {
                    red.DefaultCellStyle.BackColor = Color.MistyRose;
                    red.DefaultCellStyle.ForeColor = Color.Firebrick;
                }
            }
        }

        private void UcitajPozajmice()
        {
            _gridPozajmice.DataSource = Upit(@"
                SELECT p.id, p.korisnik_id AS KorisnikId,
                       CONCAT(u.ime, ' ', u.prezime) AS Korisnik, k.naslov AS Knjiga,
                       p.datum_pozajmice AS Pozajmljeno, p.rok_vracanja AS Rok, p.datum_vracanja AS Vraceno,
                       CASE WHEN p.datum_vracanja IS NOT NULL THEN 'Vraćeno'
                            WHEN p.rok_vracanja < CURDATE() THEN 'Kasni'
                            ELSE 'U roku' END AS Status
                FROM pozajmice p
                JOIN korisnici u ON u.id = p.korisnik_id
                JOIN knjige k ON k.id = p.knjiga_id
                WHERE (@samoAktivne = 0 OR p.datum_vracanja IS NULL)
                ORDER BY (p.datum_vracanja IS NULL) DESC, p.rok_vracanja, p.id",
                new MySqlParameter("@samoAktivne", _chkAktivne.Checked ? 1 : 0));

            SakrijId(_gridPozajmice);
            _gridPozajmice.Columns["KorisnikId"].Visible = false;
            Naslovi(_gridPozajmice, "Rok", "Rok vraćanja", "Vraceno", "Vraćeno");
            Datumi(_gridPozajmice, "Pozajmljeno", "Rok", "Vraceno");
            Tezine(_gridPozajmice, "Korisnik", 22, "Knjiga", 28, "Pozajmljeno", 13, "Rok", 13, "Vraceno", 13, "Status", 11);

            foreach (DataGridViewRow red in _gridPozajmice.Rows)
            {
                string status = Convert.ToString(red.Cells["Status"].Value);
                if (status == "Kasni")
                {
                    red.DefaultCellStyle.BackColor = Color.MistyRose;
                    red.DefaultCellStyle.ForeColor = Color.Firebrick;
                }
                else if (red.Cells["Vraceno"].Value != DBNull.Value)
                {
                    red.DefaultCellStyle.ForeColor = Siva;
                }
            }
        }

        private void UcitajZahteve()
        {
            _gridZahtevi.DataSource = Upit(@"
                SELECT z.id, CONCAT(u.ime, ' ', u.prezime) AS Korisnik, u.email AS Email,
                       z.datum_zahteva AS Poslat,
                       (SELECT COUNT(*) FROM pozajmice p
                        WHERE p.korisnik_id = z.korisnik_id
                          AND ( (p.datum_vracanja IS NOT NULL AND p.datum_vracanja > p.rok_vracanja)
                             OR (p.datum_vracanja IS NULL AND p.rok_vracanja < CURDATE()) )) AS Kasnjenja,
                       CASE z.status
                         WHEN 'na_cekanju' THEN 'Na čekanju'
                         WHEN 'odobren' THEN 'Odobren'
                         WHEN 'odbijen' THEN 'Odbijen'
                         ELSE 'Iskorišćeno'
                       END AS Status,
                       z.status AS Kod
                FROM zahtevi z
                JOIN korisnici u ON u.id = z.korisnik_id
                WHERE (@samoCekanje = 0 OR z.status = 'na_cekanju')
                ORDER BY (z.status = 'na_cekanju') DESC, z.datum_zahteva DESC, z.id DESC",
                new MySqlParameter("@samoCekanje", _chkCekanje.Checked ? 1 : 0));

            SakrijId(_gridZahtevi);
            _gridZahtevi.Columns["Kod"].Visible = false;
            Naslovi(_gridZahtevi, "Poslat", "Zahtev poslat", "Kasnjenja", "Kašnjenja");
            _gridZahtevi.Columns["Poslat"].DefaultCellStyle.Format = "dd.MM.yyyy. HH:mm";
            _gridZahtevi.Columns["Kasnjenja"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _gridZahtevi.Columns["Kasnjenja"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Tezine(_gridZahtevi, "Korisnik", 24, "Email", 28, "Poslat", 18, "Kasnjenja", 12, "Status", 16);

            foreach (DataGridViewRow red in _gridZahtevi.Rows)
            {
                string kod = Convert.ToString(red.Cells["Kod"].Value);
                if (kod == "na_cekanju")
                {
                    red.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 220);
                }
                else if (kod == "odobren")
                {
                    red.DefaultCellStyle.BackColor = Color.FromArgb(226, 240, 226);
                    red.DefaultCellStyle.ForeColor = Color.FromArgb(30, 110, 60);
                }
                else if (kod == "odbijen")
                {
                    red.DefaultCellStyle.BackColor = Color.MistyRose;
                    red.DefaultCellStyle.ForeColor = Color.Firebrick;
                }
                else
                {
                    red.DefaultCellStyle.ForeColor = Siva;
                }
            }

            // broj zahteva na cekanju pise pored stavke u meniju
            int naCekanju = Convert.ToInt32(
                Upit("SELECT COUNT(*) AS n FROM zahtevi WHERE status = 'na_cekanju'").Rows[0]["n"]);
            _nav[4].Text = naCekanju > 0 ? "Zahtevi (" + naCekanju + ")" : "Zahtevi";
        }

        // ------------------------------------------------------------------
        // AKCIJE
        // ------------------------------------------------------------------

        private void DodajKnjigu(object sender, EventArgs e)
        {
            string naslov = _txtNaslov.Text.Trim();
            string autor = _txtAutor.Text.Trim();

            if (naslov == "" || autor == "" || _cmbKategorija.SelectedValue == null)
            {
                MessageBox.Show("Unesi naslov, autora i izaberi kategoriju.");
                return;
            }

            string sql = @"INSERT INTO knjige (naslov, autor, godina_izdanja, kolicina, kategorija_id)
                           VALUES (@naslov, @autor, @godina, @kolicina, @kat)";

            try
            {
                using (var conn = new MySqlConnection(Db.ConnStr))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@naslov", naslov);
                    cmd.Parameters.AddWithValue("@autor", autor);
                    cmd.Parameters.AddWithValue("@godina", (int)_numGodina.Value);
                    cmd.Parameters.AddWithValue("@kolicina", (int)_numKolicina.Value);
                    cmd.Parameters.AddWithValue("@kat", Convert.ToInt32(_cmbKategorija.SelectedValue));
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                _txtNaslov.Clear();
                _txtAutor.Clear();
                _numKolicina.Value = 1;
                _txtNaslov.Focus();
                OsveziSve();
                MessageBox.Show("Knjiga je dodata.");
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Greška sa bazom: " + ex.Message);
            }
        }

        private void VratiKnjigu(object sender, EventArgs e)
        {
            if (_gridPozajmice.CurrentRow == null)
            {
                MessageBox.Show("Izaberi pozajmicu iz tabele.");
                return;
            }

            if (_gridPozajmice.CurrentRow.Cells["Vraceno"].Value != DBNull.Value)
            {
                MessageBox.Show("Ova knjiga je već vraćena.");
                return;
            }

            int id = Convert.ToInt32(_gridPozajmice.CurrentRow.Cells["id"].Value);
            string knjiga = Convert.ToString(_gridPozajmice.CurrentRow.Cells["Knjiga"].Value);
            string korisnik = Convert.ToString(_gridPozajmice.CurrentRow.Cells["Korisnik"].Value);

            var odgovor = MessageBox.Show(
                "Označiti knjigu „" + knjiga + "“ (" + korisnik + ") kao vraćenu?",
                "Vraćanje knjige", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (odgovor != DialogResult.Yes) return;

            try
            {
                using (var conn = new MySqlConnection(Db.ConnStr))
                using (var cmd = new MySqlCommand(
                    "UPDATE pozajmice SET datum_vracanja = CURDATE() WHERE id = @id AND datum_vracanja IS NULL", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                OsveziSve();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Greška sa bazom: " + ex.Message);
            }
        }

        // noviStatus: "odobren" ili "odbijen"
        private void ObradiZahtev(string noviStatus)
        {
            if (_gridZahtevi.CurrentRow == null)
            {
                MessageBox.Show("Izaberi zahtev iz tabele.");
                return;
            }

            if (Convert.ToString(_gridZahtevi.CurrentRow.Cells["Kod"].Value) != "na_cekanju")
            {
                MessageBox.Show("Ovaj zahtev je već obrađen.");
                return;
            }

            int id = Convert.ToInt32(_gridZahtevi.CurrentRow.Cells["id"].Value);
            string korisnik = Convert.ToString(_gridZahtevi.CurrentRow.Cells["Korisnik"].Value);

            string pitanje = noviStatus == "odobren"
                ? "Odobriti korisniku „" + korisnik + "“ jednu pozajmicu uprkos blokadi?"
                : "Odbiti zahtev korisnika „" + korisnik + "“?";

            var odgovor = MessageBox.Show(pitanje, "Zahtev za odobrenje",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (odgovor != DialogResult.Yes) return;

            try
            {
                int izmenjeno;
                using (var conn = new MySqlConnection(Db.ConnStr))
                using (var cmd = new MySqlCommand(
                    @"UPDATE zahtevi SET status = @status, datum_odluke = NOW()
                      WHERE id = @id AND status = 'na_cekanju'", conn))
                {
                    cmd.Parameters.AddWithValue("@status", noviStatus);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    izmenjeno = cmd.ExecuteNonQuery();
                }

                if (izmenjeno == 0)
                    MessageBox.Show("Ovaj zahtev je u međuvremenu već obrađen.");

                OsveziSve();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Greška sa bazom: " + ex.Message);
            }
        }

        private void Odjava(object sender, EventArgs e)
        {
            Sesija.Id = 0;
            Sesija.Ime = null;
            Sesija.Uloga = null;
            this.Close();
        }
    }

    // ----------------------------------------------------------------------
    // POMOCNE KONTROLE (ostaju u ovom fajlu, ispod forme)
    // ----------------------------------------------------------------------

    public class NavButton : Button
    {
        public string Glyph { get; set; } = "";

        private bool _aktivan;
        public bool Aktivan
        {
            get { return _aktivan; }
            set { _aktivan = value; Invalidate(); }
        }

        private bool _hover;

        public NavButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            TabStop = false;
            DoubleBuffered = true;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : SystemColors.Control);

            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            if (_aktivan || _hover)
            {
                using (var path = Zaobljeno.Putanja(r, 8))
                using (var br = new SolidBrush(_aktivan ? Color.FromArgb(229, 185, 107) : Color.FromArgb(35, 60, 105)))
                    g.FillPath(br, path);
            }

            Color boja = _aktivan ? Color.FromArgb(23, 43, 77) : Color.White;

            using (var fi = new Font("Segoe MDL2 Assets", 14f))
                TextRenderer.DrawText(g, Glyph, fi, new Rectangle(12, 0, 32, Height), boja,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);

            using (var ft = new Font("Segoe UI", 11.5f, _aktivan ? FontStyle.Bold : FontStyle.Regular))
                TextRenderer.DrawText(g, Text, ft, new Rectangle(52, 0, Width - 56, Height), boja,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
        }
    }

    public class DonutPanel : Panel
    {
        private int _dostupne, _pozajmljene, _kasnjenja;

        private static readonly Color BojaDostupne = Color.FromArgb(23, 43, 77);
        private static readonly Color BojaPozajmljene = Color.FromArgb(229, 185, 107);
        private static readonly Color BojaKasnjenja = Color.FromArgb(214, 40, 40);
        private static readonly Color Tamna = Color.FromArgb(28, 39, 51);

        public DonutPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        public void Postavi(int dostupne, int pozajmljene, int kasnjenja)
        {
            _dostupne = dostupne;
            _pozajmljene = pozajmljene;
            _kasnjenja = kasnjenja;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int debljina = 30;
            int velicina = Math.Min(Width, Height) - debljina - 4;
            var r = new Rectangle((Width - velicina) / 2, (Height - velicina) / 2, velicina, velicina);
            int ukupno = _dostupne + _pozajmljene + _kasnjenja;

            using (var pozadina = new Pen(Color.FromArgb(225, 222, 214), debljina))
                g.DrawEllipse(pozadina, r);

            if (ukupno > 0)
            {
                float start = -90f;
                Segment(g, r, debljina, BojaDostupne, ref start, _dostupne, ukupno);
                Segment(g, r, debljina, BojaPozajmljene, ref start, _pozajmljene, ukupno);
                Segment(g, r, debljina, BojaKasnjenja, ref start, _kasnjenja, ukupno);
            }

            int procenat = ukupno > 0 ? (int)Math.Round(100.0 * _dostupne / ukupno) : 0;
            var flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
            using (var f1 = new Font("Segoe UI", 20f, FontStyle.Bold))
                TextRenderer.DrawText(g, procenat + "%", f1, new Rectangle(0, Height / 2 - 30, Width, 32), Tamna, flags);
            using (var f2 = new Font("Segoe UI", 11f))
                TextRenderer.DrawText(g, "Dostupno", f2, new Rectangle(0, Height / 2 + 2, Width, 22), Tamna, flags);
        }

        private static void Segment(Graphics g, Rectangle r, int debljina, Color boja, ref float start, int vrednost, int ukupno)
        {
            if (vrednost <= 0) return;
            float ugao = 360f * vrednost / ukupno;
            using (var pen = new Pen(boja, debljina))
                g.DrawArc(pen, r, start, ugao);
            start += ugao;
        }
    }

    public class BarListPanel : Panel
    {
        private readonly List<string> _nazivi = new List<string>();
        private readonly List<int> _vrednosti = new List<int>();

        public BarListPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        public void Postavi(List<string> nazivi, List<int> vrednosti)
        {
            _nazivi.Clear();
            _vrednosti.Clear();
            _nazivi.AddRange(nazivi);
            _vrednosti.AddRange(vrednosti);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            Color tamna = Color.FromArgb(28, 39, 51);
            Color traka = Color.FromArgb(225, 222, 214);
            Color navy = Color.FromArgb(23, 43, 77);

            using (var br = new SolidBrush(Color.FromArgb(221, 227, 238)))
                g.FillRectangle(br, 0, 0, Width, 28);

            var fl = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
            using (var fb = new Font("Segoe UI", 10f, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Naslov", fb, new Rectangle(8, 0, 150, 28), tamna, fl | TextFormatFlags.Left);
                TextRenderer.DrawText(g, "Broj pozajmica", fb, new Rectangle(Width - 128, 0, 120, 28), tamna, fl | TextFormatFlags.Right);
            }

            int max = 1;
            foreach (int v in _vrednosti) if (v > max) max = v;

            int naslovSirina = (int)(Width * 0.34);
            int barX = naslovSirina + 14;
            int barSirina = Math.Max(10, Width - barX - 140);

            using (var f = new Font("Segoe UI", 10f))
            using (var linija = new Pen(traka))
            {
                for (int i = 0; i < _nazivi.Count; i++)
                {
                    int y = 28 + i * 32;

                    TextRenderer.DrawText(g, _nazivi[i], f, new Rectangle(8, y, naslovSirina, 32), tamna,
                        fl | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

                    using (var b = new SolidBrush(traka))
                        g.FillRectangle(b, barX, y + 11, barSirina, 10);
                    int popunjeno = (int)(barSirina * (double)_vrednosti[i] / max);
                    using (var b = new SolidBrush(navy))
                        g.FillRectangle(b, barX, y + 11, popunjeno, 10);

                    TextRenderer.DrawText(g, _vrednosti[i].ToString(), f, new Rectangle(Width - 128, y, 120, 32), tamna,
                        fl | TextFormatFlags.Right);

                    g.DrawLine(linija, 0, y + 31, Width, y + 31);
                }
            }
        }
    }

    // Jednostavan grafikon bez dodatnih biblioteka: linijski ili horizontalni stubicasti.
    public class ReportChartPanel : Panel
    {
        private readonly List<string> _oznake = new List<string>();
        private readonly List<int> _vrednosti = new List<int>();
        public string ChartTitle { get; set; } = "";
        public bool HorizontalBars { get; set; }

        public ReportChartPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BorderStyle = BorderStyle.FixedSingle;
        }

        public void Postavi(List<string> oznake, List<int> vrednosti, bool horizontal)
        {
            _oznake.Clear();
            _vrednosti.Clear();
            _oznake.AddRange(oznake);
            _vrednosti.AddRange(vrednosti);
            HorizontalBars = horizontal;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color navy = Color.FromArgb(23, 43, 77);
            Color zlatna = Color.FromArgb(229, 185, 107);
            Color tamna = Color.FromArgb(28, 39, 51);
            Color siva = Color.FromArgb(120, 128, 138);
            using (var naslovFont = new Font("Segoe UI", 11f, FontStyle.Bold))
                TextRenderer.DrawText(g, ChartTitle, naslovFont, new Rectangle(14, 8, Width - 28, 28),
                    tamna, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

            if (_vrednosti.Count == 0)
            {
                using (var f = new Font("Segoe UI", 10f))
                    TextRenderer.DrawText(g, "Nema podataka za izabrani period.", f,
                        new Rectangle(12, 45, Width - 24, Height - 55), siva,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            int max = Math.Max(1, _vrednosti.Max());
            if (HorizontalBars)
            {
                int y0 = 48;
                int redVisina = Math.Max(27, (Height - 62) / Math.Max(1, _vrednosti.Count));
                int labelW = Math.Min(145, Width / 2);
                int barX = labelW + 12;
                int barW = Math.Max(20, Width - barX - 36);
                using (var f = new Font("Segoe UI", 8.5f))
                using (var fb = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                {
                    for (int i = 0; i < _vrednosti.Count; i++)
                    {
                        int y = y0 + i * redVisina;
                        TextRenderer.DrawText(g, _oznake[i], f, new Rectangle(10, y, labelW, redVisina - 2),
                            tamna, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                        using (var bg = new SolidBrush(Color.FromArgb(228, 225, 218)))
                            g.FillRectangle(bg, barX, y + 8, barW, 11);
                        int fill = (int)(barW * (double)_vrednosti[i] / max);
                        using (var fg = new SolidBrush(i == 0 ? zlatna : navy))
                            g.FillRectangle(fg, barX, y + 8, fill, 11);
                        TextRenderer.DrawText(g, _vrednosti[i].ToString(), fb,
                            new Rectangle(Width - 34, y, 28, redVisina - 2), tamna,
                            TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
                    }
                }
            }
            else
            {
                int left = 42, right = 16, top = 52, bottom = 42;
                int chartW = Math.Max(20, Width - left - right);
                int chartH = Math.Max(20, Height - top - bottom);
                int n = _vrednosti.Count;
                using (var gridPen = new Pen(Color.FromArgb(225, 222, 214)))
                using (var linePen = new Pen(navy, 2.5f))
                using (var pointBrush = new SolidBrush(zlatna))
                using (var f = new Font("Segoe UI", 8f))
                {
                    for (int i = 0; i <= 4; i++)
                    {
                        int y = top + chartH - chartH * i / 4;
                        g.DrawLine(gridPen, left, y, left + chartW, y);
                        int value = max * i / 4;
                        TextRenderer.DrawText(g, value.ToString(), f, new Rectangle(2, y - 8, 34, 16),
                            siva, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                    }

                    PointF[] points = new PointF[n];
                    for (int i = 0; i < n; i++)
                    {
                        float x = n == 1 ? left + chartW / 2f : left + chartW * i / (float)(n - 1);
                        float y = top + chartH - chartH * _vrednosti[i] / (float)max;
                        points[i] = new PointF(x, y);
                    }
                    if (n > 1) g.DrawLines(linePen, points);
                    for (int i = 0; i < n; i++)
                    {
                        g.FillEllipse(pointBrush, points[i].X - 4, points[i].Y - 4, 8, 8);
                        int korak = n > 18 ? 3 : n > 10 ? 2 : 1;
                        if (i % korak == 0 || i == n - 1)
                        {
                            Rectangle r = new Rectangle((int)points[i].X - 24, top + chartH + 7, 48, 25);
                            TextRenderer.DrawText(g, _oznake[i], f, r, tamna,
                                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.EndEllipsis);
                        }
                    }
                }
            }
        }
    }

    // ----------------------------------------------------------------------
    // PROZOR ZA ADMINA: ISTORIJA POZAJMICA JEDNOG KORISNIKA
    // ----------------------------------------------------------------------

    public class FrmIstorijaKorisnika : Form
    {
        private static readonly Color Navy = Color.FromArgb(23, 43, 77);
        private static readonly Color Krem = Color.FromArgb(242, 239, 233);
        private static readonly Color Tamna = Color.FromArgb(28, 39, 51);
        private static readonly Color Siva = Color.FromArgb(91, 104, 119);

        private readonly int _korisnikId;
        private readonly DataGridView _grid;
        private readonly Label _lblKorisnik;
        private readonly Label _sazetak;

        public FrmIstorijaKorisnika(int korisnikId)
        {
            _korisnikId = korisnikId;

            Text = "Istorija pozajmica korisnika";
            ClientSize = new Size(860, 550);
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
                Location = new Point(24, 16)
            };

            _lblKorisnik = new Label
            {
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Navy,
                AutoSize = true,
                Location = new Point(27, 60)
            };

            _sazetak = new Label
            {
                Font = new Font("Segoe UI", 11f),
                ForeColor = Siva,
                AutoSize = true,
                Location = new Point(27, 88)
            };

            _grid = new DataGridView
            {
                Location = new Point(24, 122),
                Size = new Size(812, 350),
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
                Location = new Point(686, 490),
                Size = new Size(150, 42),
                Radius = 10
            };
            btnZatvori.Click += (s, e) => Close();
            CancelButton = btnZatvori;   // Esc zatvara prozor

            Controls.Add(naslov);
            Controls.Add(_lblKorisnik);
            Controls.Add(_sazetak);
            Controls.Add(_grid);
            Controls.Add(btnZatvori);

            Ucitaj();
        }

        private void Ucitaj()
        {
            try
            {
                // ime i email korisnika cije istorije gledamo
                using (var conn = new MySqlConnection(Db.ConnStr))
                using (var cmd = new MySqlCommand(
                    "SELECT CONCAT(ime, ' ', prezime) AS ime, email FROM korisnici WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", _korisnikId);
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                            _lblKorisnik.Text = r.GetString("ime") + "  (" + r.GetString("email") + ")";
                    }
                }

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

                var dt = new DataTable();
                using (var conn = new MySqlConnection(Db.ConnStr))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@korisnik", _korisnikId);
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

                int kasnjenja = FrmKorisnik.BrojKasnjenja(_korisnikId);
                string tekst = "Ukupno pozajmica: " + dt.Rows.Count +
                               "     |     Kašnjenja: " + kasnjenja + " (blokada pri " + FrmKorisnik.MaxKasnjenja + ")";

                if (kasnjenja >= FrmKorisnik.MaxKasnjenja)
                {
                    int zahtevId;
                    string zahtev = FrmKorisnik.StatusZahteva(_korisnikId, out zahtevId);

                    if (zahtev == "odobren")
                    {
                        tekst += "  –  odobrena jedna pozajmica";
                        _sazetak.ForeColor = Color.FromArgb(30, 110, 60);
                    }
                    else if (zahtev == "na_cekanju")
                    {
                        tekst += "  –  blokiran, zahtev čeka odobrenje";
                        _sazetak.ForeColor = Color.Firebrick;
                    }
                    else if (zahtev == "odbijen")
                    {
                        tekst += "  –  blokiran, zahtev je odbijen";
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