CREATE DATABASE  IF NOT EXISTS `vrchemistry` /*!40100 DEFAULT CHARACTER SET utf8mb3 */ /*!80016 DEFAULT ENCRYPTION='N' */;
USE `vrchemistry`;
-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: localhost    Database: vrchemistry
-- ------------------------------------------------------
-- Server version	8.0.46

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `menuelement`
--

DROP TABLE IF EXISTS `menuelement`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `menuelement` (
  `menuId` varchar(50) NOT NULL,
  `title` varchar(20) NOT NULL,
  `description` mediumtext NOT NULL,
  PRIMARY KEY (`menuId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `menuelement`
--

LOCK TABLES `menuelement` WRITE;
/*!40000 ALTER TABLE `menuelement` DISABLE KEYS */;
INSERT INTO `menuelement` VALUES ('0','General','General pages'),('1','My page','Profile management'),('2','Students','Student management'),('3','Admin','Admin related functions');
/*!40000 ALTER TABLE `menuelement` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `quiz`
--

DROP TABLE IF EXISTS `quiz`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `quiz` (
  `quizId` varchar(20) NOT NULL,
  `title` varchar(45) NOT NULL,
  `maxScore` int NOT NULL,
  `kind` varchar(50) NOT NULL DEFAULT 'Reaction',
  `tableScope` varchar(50) DEFAULT 'All',
  `categories` varchar(255) DEFAULT NULL,
  `symbols` varchar(255) DEFAULT NULL,
  `activityIds` varchar(255) DEFAULT NULL,
  `questionCount` int DEFAULT '0',
  `ownerId` varchar(50) DEFAULT NULL,
  PRIMARY KEY (`quizId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `quiz`
--

LOCK TABLES `quiz` WRITE;
/*!40000 ALTER TABLE `quiz` DISABLE KEYS */;
INSERT INTO `quiz` VALUES ('ELECTRONES','Quiz de Electrones',100,'ElectronShells','All',NULL,'H,He,Li',NULL,0,'diego1'),('FORMULAS','Quiz de Fórmulas',100,'Formula','All',NULL,NULL,'H2O,CO2',0,'diego1'),('Prueba1','Quiz Prueba',100,'PeriodicTable','Categories','NobleGas',NULL,NULL,0,'diego1'),('Prueba2','Quiz Prueba 2',100,'PeriodicTable','Categories','NobleGas',NULL,NULL,0,'diego1'),('REACCIONES','Quiz de Reacciones',100,'Reaction','All',NULL,NULL,'gas-bubbles,oxygen-foam',0,'diego1'),('TABLA','Quiz de Tabla Periódica',100,'PeriodicTable','Categories','AlkaliMetal',NULL,NULL,0,'diego1');
/*!40000 ALTER TABLE `quiz` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `quizattempt`
--

DROP TABLE IF EXISTS `quizattempt`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `quizattempt` (
  `studentId` varchar(20) NOT NULL,
  `quizId` varchar(20) NOT NULL,
  `attemptId` varchar(45) NOT NULL,
  `score` int NOT NULL,
  `maxScore` int NOT NULL,
  `attemptDate` date NOT NULL,
  PRIMARY KEY (`studentId`,`quizId`,`attemptId`),
  KEY `fk_studentList_has_Quiz_Quiz1_idx` (`quizId`),
  KEY `fk_studentList_has_Quiz_studentList1_idx` (`studentId`),
  CONSTRAINT `fk_studentList_has_Quiz_Quiz1` FOREIGN KEY (`quizId`) REFERENCES `quiz` (`quizId`),
  CONSTRAINT `fk_studentList_has_Quiz_studentList1` FOREIGN KEY (`studentId`) REFERENCES `studentlist` (`studentId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `quizattempt`
--

LOCK TABLES `quizattempt` WRITE;
/*!40000 ALTER TABLE `quizattempt` DISABLE KEYS */;
INSERT INTO `quizattempt` VALUES ('S111','FORMULAS','ATT-1794862865565',1,2,'2026-11-16'),('S111','Prueba1','ATT-1794906361117',1,118,'2026-11-17'),('S111','Prueba1','ATT-1794907177484',6,6,'2026-11-17'),('S111','REACCIONES','ATT-1794914789909',0,2,'2026-11-17'),('S111','TABLA','ATT-1794557820033',8,10,'2026-11-13'),('S222','FORMULAS','ATT-1794911582882',1,2,'2026-11-17'),('S222','FORMULAS','ATT-1796394063849',2,2,'2026-12-04'),('S222','FORMULAS','ATT-1796394561822',2,2,'2026-12-04'),('S222','Prueba1','ATT-1796395912020',2,6,'2026-12-04'),('S222','Prueba1','ATT-1796396152278',4,6,'2026-12-04'),('S222','Prueba1','ATT-1796398692384',0,6,'2026-12-04'),('S222','Prueba2','ATT-1794911513807',6,6,'2026-11-17'),('S222','REACCIONES','ATT-1796391412203',0,2,'2026-12-04'),('S222','REACCIONES','ATT-1796393573186',1,6,'2026-12-04'),('S222','REACCIONES','ATT-1796397132050',0,2,'2026-12-04'),('S222','TABLA','ATT-1796394370665',2,10,'2026-12-04'),('S222','TABLA','ATT-1796396925608',2,10,'2026-12-04');
/*!40000 ALTER TABLE `quizattempt` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `role`
--

DROP TABLE IF EXISTS `role`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `role` (
  `roleId` varchar(20) NOT NULL,
  `roleName` varchar(45) NOT NULL,
  `description` mediumtext NOT NULL,
  PRIMARY KEY (`roleId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `role`
--

LOCK TABLES `role` WRITE;
/*!40000 ALTER TABLE `role` DISABLE KEYS */;
INSERT INTO `role` VALUES ('rol0','Non-Users','Non-Users, are not allowed to have access.'),('rol1','Users/Teachers','Teacher Role, allow access to my page and student pages.'),('rol2','Admin','Admin Role, aallow access to my pages, students and admin pages.');
/*!40000 ALTER TABLE `role` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `roleuser`
--

DROP TABLE IF EXISTS `roleuser`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `roleuser` (
  `userId` varchar(20) NOT NULL,
  `roleId` varchar(20) NOT NULL,
  `dateAssign` date NOT NULL,
  PRIMARY KEY (`userId`,`roleId`),
  KEY `fk_user_has_role_role1_idx` (`roleId`),
  KEY `fk_user_has_role_user1_idx` (`userId`),
  CONSTRAINT `fk_user_has_role_role1` FOREIGN KEY (`roleId`) REFERENCES `role` (`roleId`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_user_has_role_user1` FOREIGN KEY (`userId`) REFERENCES `user` (`userId`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `roleuser`
--

LOCK TABLES `roleuser` WRITE;
/*!40000 ALTER TABLE `roleuser` DISABLE KEYS */;
INSERT INTO `roleuser` VALUES ('admin','rol2','2026-09-01'),('diego1','rol1','2026-10-27');
/*!40000 ALTER TABLE `roleuser` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `rolewebpage`
--

DROP TABLE IF EXISTS `rolewebpage`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `rolewebpage` (
  `roleId` varchar(20) NOT NULL,
  `pageUrl` varchar(50) NOT NULL,
  `description` mediumtext NOT NULL,
  PRIMARY KEY (`roleId`,`pageUrl`),
  KEY `fk_role_has_webpage_webpage1_idx` (`pageUrl`),
  KEY `fk_role_has_webpage_role1_idx` (`roleId`),
  CONSTRAINT `fk_rolewebpage_role1` FOREIGN KEY (`roleId`) REFERENCES `role` (`roleId`),
  CONSTRAINT `fk_rolewebpage_webpage1` FOREIGN KEY (`pageUrl`) REFERENCES `webpage` (`pageUrl`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `rolewebpage`
--

LOCK TABLES `rolewebpage` WRITE;
/*!40000 ALTER TABLE `rolewebpage` DISABLE KEYS */;
INSERT INTO `rolewebpage` VALUES ('rol0','VRC_Login.html','Non-users will have access to the log in page but wont be able to log in.'),('rol1','VRC_AddStudent.jsp','Teachers can add students to their student list'),('rol1','VRC_DeleteStudent.jsp','Teachers can delete students form their student list.'),('rol1','VRC_Grades.jsp','Teachers can see the grades of their students in their student list.'),('rol1','VRC_Login.html','Teachers will be able to log in.'),('rol1','VRC_Menuelement.jsp','Teachers will have access to the menu page.'),('rol1','VRC_ModifyStudent.jsp','Teacher are allowed to modify the students in their list.'),('rol1','VRC_Quiz.jsp','Teachers can make quizzes'),('rol1','VRC_Studentlist.jsp','Teachers have access to a list  of their students'),('rol1','VRC_Validation.jsp','Teachers have access to validate their log in.'),('rol2','VRC_AdminAdd.jsp','Admins can add users.'),('rol2','VRC_AdminAddStudents.jsp','Allows admin to add students to any teacher list.'),('rol2','VRC_AdminDelete.jsp','Admins are able to delete a user.'),('rol2','VRC_AdminGrades.jsp','Admins have access to the grades of all students.'),('rol2','VRC_AdminModify.jsp','Admins can modify other users.'),('rol2','VRC_AdminModifyStudent.jsp','Admins are able to modify any student.'),('rol2','VRC_AdminQuiz.jsp','Admins have access to the quizzes.'),('rol2','VRC_AdminStudents.jsp','ives access to admins to the teachers students list.'),('rol2','VRC_Login.html','Admins will be able to log in.'),('rol2','VRC_Menuelement.jsp','Admins will have access to the menu page.'),('rol2','VRC_Validation.jsp','Admins have access to validate their log in.');
/*!40000 ALTER TABLE `rolewebpage` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `studentlist`
--

DROP TABLE IF EXISTS `studentlist`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `studentlist` (
  `studentId` varchar(20) NOT NULL,
  `studentName` varchar(50) NOT NULL,
  `userId` varchar(10) NOT NULL,
  PRIMARY KEY (`studentId`),
  KEY `userId_idx` (`userId`),
  CONSTRAINT `userId` FOREIGN KEY (`userId`) REFERENCES `user` (`userId`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `studentlist`
--

LOCK TABLES `studentlist` WRITE;
/*!40000 ALTER TABLE `studentlist` DISABLE KEYS */;
INSERT INTO `studentlist` VALUES ('S101','Mario Kempes','admin'),('S102','Leo Messi','admin'),('S111','Carol Martinez','diego1'),('S222','Gabriela Sanabia','diego1');
/*!40000 ALTER TABLE `studentlist` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `user`
--

DROP TABLE IF EXISTS `user`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `user` (
  `userId` varchar(20) NOT NULL,
  `passHash` mediumtext NOT NULL,
  `name` varchar(50) NOT NULL,
  `email` varchar(50) NOT NULL,
  PRIMARY KEY (`userId`),
  UNIQUE KEY `userID_UNIQUE` (`userId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `user`
--

LOCK TABLES `user` WRITE;
/*!40000 ALTER TABLE `user` DISABLE KEYS */;
INSERT INTO `user` VALUES ('admin','d82494f05d6917ba02f7aaa29689ccb444bb73f20380876cb05d1f37537b7892','Diego Sanabia','dsanabia1@email.uagm.edu'),('diego1','44d48ff160b45b5380c5a2fbb0dc130b1636871a3aab041cd6abade357ea6adc','Diego Sanabria','dsanabia@gmail.com');
/*!40000 ALTER TABLE `user` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `webpage`
--

DROP TABLE IF EXISTS `webpage`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `webpage` (
  `pageUrl` varchar(50) NOT NULL,
  `title` varchar(50) NOT NULL,
  `description` mediumtext NOT NULL,
  `menuId` varchar(20) NOT NULL,
  PRIMARY KEY (`pageUrl`),
  KEY `menuId_idx` (`menuId`),
  CONSTRAINT `menuId` FOREIGN KEY (`menuId`) REFERENCES `menuelement` (`menuId`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `webpage`
--

LOCK TABLES `webpage` WRITE;
/*!40000 ALTER TABLE `webpage` DISABLE KEYS */;
INSERT INTO `webpage` VALUES ('VRC_AddStudent.jsp','Add Student','Can add student to the student list of the teacher.','2'),('VRC_AdminAdd.jsp','Add User','Allows to add users.','3'),('VRC_AdminAddStudents.jsp','Add admin students','Allows admins to add students to any student list.','0'),('VRC_AdminDelete.jsp','Delete User','Allows to delete any user.','3'),('VRC_AdminGrades.jsp','Admin Grades','Admins get to access student grades.','0'),('VRC_AdminModify.jsp','Modify users','Allows to modify users.','3'),('VRC_AdminModifyStudent.jsp','Admin Modify Students','Admins get to modify students in any student list.','0'),('VRC_AdminQuiz.jsp','Admin Quiz','Will allow the admin to access the quizzes set by teachers.','3'),('VRC_AdminStudents.jsp','Admin Students','Gives access to teachers students list to the admin.','3'),('VRC_DeleteStudent.jsp','Delete Student','Can delete student from student list.','2'),('VRC_Grades.jsp','Grades','Shows the grades of the students.','0'),('VRC_Login.html','Log in','Logs in users.','0'),('VRC_Menuelement.jsp','Menu','Page that holds all the options for the menu.','0'),('VRC_ModifyStudent.jsp','Modify Student','Allows to modify students information.','2'),('VRC_Quiz.jsp','Quiz','Will allow teachers to make quizzes for their students','2'),('VRC_Studentlist.jsp','Student List','Show the students under the teacher.','2'),('VRC_Validation.jsp','Validation','Validates the users that log in.','0');
/*!40000 ALTER TABLE `webpage` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `webpageprevious`
--

DROP TABLE IF EXISTS `webpageprevious`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `webpageprevious` (
  `currentpageUrl` varchar(50) NOT NULL,
  `previouspageUrl` varchar(50) NOT NULL,
  PRIMARY KEY (`currentpageUrl`,`previouspageUrl`),
  KEY `previouspageUrl_idx` (`previouspageUrl`),
  KEY `currentPageUrl_idx` (`currentpageUrl`),
  CONSTRAINT `currentPageUrl` FOREIGN KEY (`currentpageUrl`) REFERENCES `webpage` (`pageUrl`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `previouspageUrl` FOREIGN KEY (`previouspageUrl`) REFERENCES `webpage` (`pageUrl`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `webpageprevious`
--

LOCK TABLES `webpageprevious` WRITE;
/*!40000 ALTER TABLE `webpageprevious` DISABLE KEYS */;
INSERT INTO `webpageprevious` VALUES ('VRC_AddStudent.jsp','VRC_AddStudent.jsp'),('VRC_Menuelement.jsp','VRC_AddStudent.jsp'),('VRC_AdminAdd.jsp','VRC_AdminAdd.jsp'),('VRC_Menuelement.jsp','VRC_AdminAdd.jsp'),('VRC_AdminAddStudents.jsp','VRC_AdminAddStudents.jsp'),('VRC_AdminStudents.jsp','VRC_AdminAddStudents.jsp'),('VRC_AdminDelete.jsp','VRC_AdminDelete.jsp'),('VRC_Menuelement.jsp','VRC_AdminDelete.jsp'),('VRC_AdminGrades.jsp','VRC_AdminGrades.jsp'),('VRC_AdminStudents.jsp','VRC_AdminGrades.jsp'),('VRC_AdminModify.jsp','VRC_AdminModify.jsp'),('VRC_Menuelement.jsp','VRC_AdminModify.jsp'),('VRC_AdminModifyStudent.jsp','VRC_AdminModifyStudent.jsp'),('VRC_AdminStudents.jsp','VRC_AdminModifyStudent.jsp'),('VRC_AdminQuiz.jsp','VRC_AdminQuiz.jsp'),('VRC_Menuelement.jsp','VRC_AdminQuiz.jsp'),('VRC_AdminAddStudents.jsp','VRC_AdminStudents.jsp'),('VRC_AdminGrades.jsp','VRC_AdminStudents.jsp'),('VRC_AdminModifyStudent.jsp','VRC_AdminStudents.jsp'),('VRC_AdminStudents.jsp','VRC_AdminStudents.jsp'),('VRC_Menuelement.jsp','VRC_AdminStudents.jsp'),('VRC_DeleteStudent.jsp','VRC_DeleteStudent.jsp'),('VRC_Menuelement.jsp','VRC_DeleteStudent.jsp'),('VRC_Grades.jsp','VRC_Grades.jsp'),('VRC_Studentlist.jsp','VRC_Grades.jsp'),('VRC_Login.html','VRC_Login.html'),('VRC_Validation.jsp','VRC_Login.html'),('VRC_AddStudent.jsp','VRC_Menuelement.jsp'),('VRC_AdminAdd.jsp','VRC_Menuelement.jsp'),('VRC_AdminDelete.jsp','VRC_Menuelement.jsp'),('VRC_AdminModify.jsp','VRC_Menuelement.jsp'),('VRC_AdminQuiz.jsp','VRC_Menuelement.jsp'),('VRC_AdminStudents.jsp','VRC_Menuelement.jsp'),('VRC_DeleteStudent.jsp','VRC_Menuelement.jsp'),('VRC_Menuelement.jsp','VRC_Menuelement.jsp'),('VRC_ModifyStudent.jsp','VRC_Menuelement.jsp'),('VRC_Quiz.jsp','VRC_Menuelement.jsp'),('VRC_Studentlist.jsp','VRC_Menuelement.jsp'),('VRC_Menuelement.jsp','VRC_ModifyStudent.jsp'),('VRC_ModifyStudent.jsp','VRC_ModifyStudent.jsp'),('VRC_Menuelement.jsp','VRC_Quiz.jsp'),('VRC_Quiz.jsp','VRC_Quiz.jsp'),('VRC_Grades.jsp','VRC_Studentlist.jsp'),('VRC_Menuelement.jsp','VRC_Studentlist.jsp'),('VRC_Studentlist.jsp','VRC_Studentlist.jsp'),('VRC_Menuelement.jsp','VRC_Validation.jsp');
/*!40000 ALTER TABLE `webpageprevious` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping events for database 'vrchemistry'
--

--
-- Dumping routines for database 'vrchemistry'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-08 13:33:26
