-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1:3307
-- Generation Time: Nov 24, 2025 at 06:27 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.0.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `petdb`
--

-- --------------------------------------------------------

--
-- Table structure for table `pets`
--

CREATE TABLE `pets` (
  `pet_id` int(11) NOT NULL,
  `pet_name` varchar(100) DEFAULT NULL,
  `species` varchar(50) DEFAULT NULL,
  `breed` varchar(100) DEFAULT NULL,
  `gender` varchar(10) DEFAULT NULL,
  `owner_name` varchar(100) DEFAULT NULL,
  `owner_contact` varchar(50) DEFAULT NULL,
  `check_in` datetime DEFAULT NULL,
  `check_out` datetime DEFAULT NULL,
  `status` varchar(20) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `pets`
--

INSERT INTO `pets` (`pet_id`, `pet_name`, `species`, `breed`, `gender`, `owner_name`, `owner_contact`, `check_in`, `check_out`, `status`) VALUES
(1, 'Uri', 'Dog', 'canine', 'Female', 'Roshan Grate', '09667324253', '2025-11-23 19:31:24', NULL, 'Checked In'),
(4, 'Fiya', 'Dog', 'Chowchow', 'Female', 'Tina', '09205226061', '2025-11-23 21:52:42', '2025-11-23 21:52:42', 'Checked Out'),
(5, 'Buddy', 'Dog', 'Labrador Retriever', 'Male', 'Anna Santos', '09171234567', '2025-11-20 00:00:00', NULL, 'Checked In'),
(6, 'Mochi', 'Cat', 'Persian', 'Female', 'Mark Rivera', '09182345678', '2025-11-21 00:00:00', NULL, 'Checked In'),
(7, 'Shadow', 'Dog', 'German Shepherd', 'Male', 'Luis Cruz', '09193456789', '2025-11-22 00:00:00', '2025-11-24 17:24:50', 'Checked Out'),
(8, 'Luna', 'Cat', 'Siamese', 'Female', 'Jenny Aquino', '09204567891', '2025-11-18 00:00:00', NULL, 'Checked In'),
(9, 'Coco', 'Dog', 'Poodle', 'Male', 'Robert Gomez', '09215678912', '2025-11-19 00:00:00', '2025-11-24 17:24:50', 'Checked Out'),
(10, 'Nala', 'Cat', 'Maine Coon', 'Female', 'Sophia Lim', '09226789123', '2025-11-22 00:00:00', NULL, 'Checked In'),
(11, 'Tiger', 'Dog', 'Bulldog', 'Male', 'Jason Reyes', '09237891234', '2025-11-20 00:00:00', NULL, 'Checked In'),
(12, 'Mimi', 'Cat', 'Ragdoll', 'Female', 'Katrina De Leon', '09248912345', '2025-11-21 00:00:00', '2025-11-24 17:24:50', 'Checked Out'),
(13, 'Rocky', 'Dog', 'Beagle', 'Male', 'Peter Morales', '09259023456', '2025-11-17 00:00:00', NULL, 'Checked In'),
(15, 'Mimiyuh', 'Dog', 'chowchow', 'Female', 'Ashana Derequito', '0952736660', '2025-11-24 16:56:53', NULL, 'Checked In');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `pets`
--
ALTER TABLE `pets`
  ADD PRIMARY KEY (`pet_id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `pets`
--
ALTER TABLE `pets`
  MODIFY `pet_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=18;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
