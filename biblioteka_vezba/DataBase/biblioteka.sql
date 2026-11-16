-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Nov 16, 2026 at 10:40 AM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `biblioteka`
--

-- --------------------------------------------------------

--
-- Table structure for table `kategorije`
--

CREATE TABLE `kategorije` (
  `id` int(11) NOT NULL,
  `naziv` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `kategorije`
--

INSERT INTO `kategorije` (`id`, `naziv`) VALUES
(3, 'Istorija'),
(2, 'Nauka'),
(4, 'Programiranje'),
(1, 'Roman');

-- --------------------------------------------------------

--
-- Table structure for table `knjige`
--

CREATE TABLE `knjige` (
  `id` int(11) NOT NULL,
  `naslov` varchar(150) NOT NULL,
  `autor` varchar(100) NOT NULL,
  `godina_izdanja` year(4) DEFAULT NULL,
  `kolicina` int(11) NOT NULL DEFAULT 1,
  `kategorija_id` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `knjige`
--

INSERT INTO `knjige` (`id`, `naslov`, `autor`, `godina_izdanja`, `kolicina`, `kategorija_id`) VALUES
(1, 'Na Drini ćuprija', 'Ivo Andrić', '1945', 3, 1),
(2, 'Kratka istorija vremena', 'Stephen Hawking', '1988', 2, 2),
(3, 'Istorija Srba', 'Slobodan Jovanović', '1925', 1, 3),
(4, 'Python za početnike', 'Eric Matthes', '2019', 4, 4),
(5, 'Derviš i smrt', 'Meša Selimović', '1966', 2, 1),
(6, 'Prokleta avlija', 'Ivo Andrić', '1954', 3, 1),
(7, 'Hazarski rečnik', 'Milorad Pavić', '1984', 2, 1),
(8, 'Seobe', 'Miloš Crnjanski', '1929', 1, 1),
(9, 'Kosmos', 'Carl Sagan', '1980', 2, 2),
(10, 'Egoistični gen', 'Richard Dawkins', '1976', 2, 2),
(11, 'Sedam kratkih lekcija iz fizike', 'Carlo Rovelli', '2014', 3, 2),
(12, 'Sapiens', 'Yuval Noah Harari', '2011', 3, 3),
(13, 'Čist kod', 'Robert C. Martin', '2008', 2, 4),
(14, 'Eloquent JavaScript', 'Marijn Haverbeke', '2018', 2, 4),
(15, 'Automate the Boring Stuff with Python', 'Al Sweigart', '2019', 3, 4),
(16, 'Umetnost pobjede', 'Fill Night', '2019', 1, 2);

-- --------------------------------------------------------

--
-- Table structure for table `korisnici`
--

CREATE TABLE `korisnici` (
  `id` int(11) NOT NULL,
  `ime` varchar(50) NOT NULL,
  `prezime` varchar(50) NOT NULL,
  `email` varchar(100) NOT NULL,
  `lozinka` varchar(255) NOT NULL,
  `uloga` enum('admin','korisnik') NOT NULL DEFAULT 'korisnik',
  `datum_registracije` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `korisnici`
--

INSERT INTO `korisnici` (`id`, `ime`, `prezime`, `email`, `lozinka`, `uloga`, `datum_registracije`) VALUES
(1, 'Admin', 'Adminović', 'admin@biblioteka.rs', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'admin', '2026-10-24 07:25:13'),
(2, 'Marko', 'Marković', 'marko@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-10-24 07:25:13'),
(4, 'Zejd', 'Plojović', 'plojoviczejd@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-10-24 09:09:00'),
(5, 'Anesa', 'Pramenkovic', 'anesa@email.com', '$2a$11$pjpdYS6yPTr5bqBlyM3heucl7zksbTf0cp8GJ46xuHQ1lpK83RNoW', 'korisnik', '2026-10-31 08:28:21'),
(6, 'Amar', 'Halilović', 'amar.halilovic@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-01-12 09:15:00'),
(7, 'Lejla', 'Karić', 'lejla.karic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-01-19 13:02:11'),
(8, 'Bakir', 'Džanko', 'bakir.dzanko@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-01-27 08:40:35'),
(9, 'Amina', 'Mujkanović', 'amina.mujkanovic@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-02-03 15:21:08'),
(10, 'Eldar', 'Softić', 'eldar.softic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-02-10 10:05:50'),
(11, 'Emina', 'Redžepović', 'emina.redzepovic@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-02-18 12:33:27'),
(12, 'Haris', 'Ćatović', 'haris.catovic@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-02-24 07:47:19'),
(13, 'Selma', 'Hodžić', 'selma.hodzic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-03-02 16:12:44'),
(14, 'Adnan', 'Bećirović', 'adnan.becirovic@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-03-09 11:28:03'),
(15, 'Jasmina', 'Kurtović', 'jasmina.kurtovic@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-03-15 09:09:58'),
(16, 'Nermin', 'Dacić', 'nermin.dacic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-03-21 14:44:31'),
(17, 'Azra', 'Rastoder', 'azra.rastoder@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-03-28 08:18:22'),
(18, 'Mirza', 'Kolašinac', 'mirza.kolasinac@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-04-04 12:55:40'),
(19, 'Ajla', 'Šaćirović', 'ajla.sacirovic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-04-11 09:36:15'),
(20, 'Tarik', 'Hadžić', 'tarik.hadzic@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-04-17 14:02:09'),
(21, 'Sara', 'Ljajić', 'sara.ljajic@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-04-23 06:25:47'),
(22, 'Nikola', 'Jovanović', 'nikola.jovanovic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-04-30 11:14:36'),
(23, 'Milica', 'Petrović', 'milica.petrovic@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-05-06 08:51:02'),
(24, 'Stefan', 'Nikolić', 'stefan.nikolic@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-05-13 13:30:25'),
(25, 'Jelena', 'Stojanović', 'jelena.stojanovic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-05-19 10:07:54'),
(26, 'Luka', 'Ilić', 'luka.ilic@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-05-26 07:43:18'),
(27, 'Ana', 'Đorđević', 'ana.djordjevic@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-06-01 15:20:33'),
(28, 'Marija', 'Pavlović', 'marija.pavlovic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-06-08 09:58:06'),
(29, 'Vuk', 'Kostić', 'vuk.kostic@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-06-14 12:16:49'),
(30, 'Teodora', 'Simić', 'teodora.simic@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-06-21 08:32:12'),
(31, 'Aleksa', 'Lazić', 'aleksa.lazic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-06-27 14:45:28'),
(32, 'Katarina', 'Mitrović', 'katarina.mitrovic@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-07-03 06:59:41'),
(33, 'Filip', 'Stanković', 'filip.stankovic@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-07-09 11:22:07'),
(34, 'Ivana', 'Todorović', 'ivana.todorovic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-07-15 10:41:53'),
(35, 'Dušan', 'Vasić', 'dusan.vasic@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-07-22 13:09:16'),
(36, 'Dino', 'Alić', 'dino.alic@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-07-29 08:27:39'),
(37, 'Merima', 'Salihović', 'merima.salihovic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-08-04 07:13:24'),
(38, 'Kenan', 'Muminović', 'kenan.muminovic@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-08-10 14:38:45'),
(39, 'Lamija', 'Bajrović', 'lamija.bajrovic@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-08-16 09:49:02'),
(40, 'Armin', 'Hasanović', 'armin.hasanovic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-08-22 12:05:30'),
(41, 'Elma', 'Suljović', 'elma.suljovic@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-08-28 10:56:17'),
(42, 'Samir', 'Ćorović', 'samir.corovic@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-09-02 08:18:43'),
(43, 'Berina', 'Zeković', 'berina.zekovic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-09-08 13:27:09'),
(44, 'Almir', 'Delić', 'almir.delic@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-09-13 07:34:56'),
(45, 'Esma', 'Šabanović', 'esma.sabanovic@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-09-19 11:48:21'),
(46, 'Muhamed', 'Kajević', 'muhamed.kajevic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-09-24 09:11:38'),
(47, 'Ajša', 'Dučić', 'ajsa.ducic@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-09-29 14:03:14'),
(48, 'Fahrudin', 'Škrijelj', 'fahrudin.skrijelj@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-10-03 08:44:27'),
(49, 'Mela', 'Hadžifejzović', 'mela.hadzifejzovic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-10-07 12:29:50'),
(50, 'Admir', 'Mehmedović', 'admir.mehmedovic@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-10-10 07:52:06'),
(51, 'Dženana', 'Rovčanin', 'dzenana.rovcanin@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-10-13 10:15:33'),
(52, 'Faruk', 'Ćeman', 'faruk.ceman@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-10-16 13:38:19'),
(53, 'Naida', 'Bukvić', 'naida.bukvic@outlook.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-10-18 09:23:44'),
(54, 'Emir', 'Lukač', 'emir.lukac@mail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-10-20 11:07:58'),
(55, 'Merjem', 'Ibrahimović', 'merjem.ibrahimovic@gmail.com', '$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', 'korisnik', '2026-10-22 08:41:12'),
(56, 'Ensar', 'Plojovic', 'ensar@gmail.com', '$2a$11$BiLKhHpqWMeWiMFpq05Vie0RQP4m0gg3L5UbSNhlMYCMsIkYwoviq', 'korisnik', '2026-11-07 12:56:03'),
(57, 'Fatih', 'Plojovic', 'fatih@gmail.com', '$2a$11$cL5qQ0tCoRKzIfVr8oYbZ.KsGlWDJE6zt7YrZQo1kkXbmy53hfmEW', 'korisnik', '2026-11-07 13:02:58'),
(58, 'Nirman', 'Kolasinac', 'nirman@gmail.com', '$2a$11$ItAmOFaIHPqTWezC2ag8hus33nO37Q6h.zuwCITOqVwwhujsBHtuO', 'korisnik', '2026-11-14 08:22:58');

-- --------------------------------------------------------

--
-- Table structure for table `pozajmice`
--

CREATE TABLE `pozajmice` (
  `id` int(11) NOT NULL,
  `korisnik_id` int(11) NOT NULL,
  `knjiga_id` int(11) NOT NULL,
  `datum_pozajmice` date NOT NULL,
  `rok_vracanja` date NOT NULL,
  `datum_vracanja` date DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `pozajmice`
--

INSERT INTO `pozajmice` (`id`, `korisnik_id`, `knjiga_id`, `datum_pozajmice`, `rok_vracanja`, `datum_vracanja`) VALUES
(1, 2, 1, '2026-10-01', '2026-10-15', '2026-10-12'),
(2, 2, 4, '2026-10-20', '2026-11-03', '2026-11-07'),
(3, 5, 13, '2026-10-31', '2026-11-14', '2026-11-07'),
(4, 5, 15, '2026-10-31', '2026-11-14', '2026-10-31'),
(5, 4, 15, '2026-10-31', '2026-11-14', '2026-10-31'),
(6, 4, 13, '2026-10-31', '2026-11-14', '2026-10-31'),
(7, 56, 13, '2026-11-07', '2026-11-21', '2026-11-14'),
(8, 58, 13, '2026-11-14', '2026-11-28', '2026-11-14'),
(9, 58, 13, '2026-11-14', '2026-11-28', '2026-11-14'),
(10, 2, 1, '2026-01-05', '2026-01-19', '2026-01-25'),
(11, 2, 2, '2026-02-02', '2026-02-16', '2026-02-20'),
(12, 2, 3, '2026-03-02', '2026-03-16', '2026-03-28'),
(13, 2, 4, '2026-04-06', '2026-04-20', '2026-04-23'),
(14, 2, 1, '2026-05-04', '2026-05-18', '2026-05-30'),
(15, 58, 13, '2026-11-14', '2026-11-28', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `zahtevi`
--

CREATE TABLE `zahtevi` (
  `id` int(11) NOT NULL,
  `korisnik_id` int(11) NOT NULL,
  `status` enum('na_cekanju','odobren','odbijen','iskorisceno') NOT NULL DEFAULT 'na_cekanju',
  `datum_zahteva` timestamp NOT NULL DEFAULT current_timestamp(),
  `datum_odluke` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `zahtevi`
--

INSERT INTO `zahtevi` (`id`, `korisnik_id`, `status`, `datum_zahteva`, `datum_odluke`) VALUES
(1, 2, 'odobren', '2026-11-14 09:24:06', '2026-11-14 09:25:15');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `kategorije`
--
ALTER TABLE `kategorije`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `naziv` (`naziv`);

--
-- Indexes for table `knjige`
--
ALTER TABLE `knjige`
  ADD PRIMARY KEY (`id`),
  ADD KEY `kategorija_id` (`kategorija_id`);

--
-- Indexes for table `korisnici`
--
ALTER TABLE `korisnici`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `email` (`email`);

--
-- Indexes for table `pozajmice`
--
ALTER TABLE `pozajmice`
  ADD PRIMARY KEY (`id`),
  ADD KEY `korisnik_id` (`korisnik_id`),
  ADD KEY `knjiga_id` (`knjiga_id`);

--
-- Indexes for table `zahtevi`
--
ALTER TABLE `zahtevi`
  ADD PRIMARY KEY (`id`),
  ADD KEY `korisnik_id` (`korisnik_id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `kategorije`
--
ALTER TABLE `kategorije`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `knjige`
--
ALTER TABLE `knjige`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=17;

--
-- AUTO_INCREMENT for table `korisnici`
--
ALTER TABLE `korisnici`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=59;

--
-- AUTO_INCREMENT for table `pozajmice`
--
ALTER TABLE `pozajmice`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=16;

--
-- AUTO_INCREMENT for table `zahtevi`
--
ALTER TABLE `zahtevi`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `knjige`
--
ALTER TABLE `knjige`
  ADD CONSTRAINT `knjige_ibfk_1` FOREIGN KEY (`kategorija_id`) REFERENCES `kategorije` (`id`) ON UPDATE CASCADE;

--
-- Constraints for table `pozajmice`
--
ALTER TABLE `pozajmice`
  ADD CONSTRAINT `pozajmice_ibfk_1` FOREIGN KEY (`korisnik_id`) REFERENCES `korisnici` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `pozajmice_ibfk_2` FOREIGN KEY (`knjiga_id`) REFERENCES `knjige` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `zahtevi`
--
ALTER TABLE `zahtevi`
  ADD CONSTRAINT `zahtevi_ibfk_1` FOREIGN KEY (`korisnik_id`) REFERENCES `korisnici` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
