 USE [SmartPOSDb]
GO

/*==============================================================================
    Seed : People (30 Records)
==============================================================================*/

INSERT INTO dbo.People (FullName, Phone, Address, Notes) VALUES
('Ahmed Hassan',        '01010000001', 'Cairo',        NULL),
('John Smith',          '01010000002', 'Alexandria',   NULL),
('Mohamed Ali',         '01010000003', 'Giza',         NULL),
('Michael Johnson',     '01010000004', 'Mansoura',     NULL),
('Omar Khaled',         '01010000005', 'Tanta',        NULL),
('David Wilson',        '01010000006', 'Zagazig',      NULL),
('Youssef Ibrahim',     '01010000007', 'Asyut',        NULL),
('Daniel Brown',        '01010000008', 'Luxor',        NULL),
('Karim Adel',          '01010000009', 'Ismailia',     NULL),
('James Miller',        '01010000010', 'Port Said',    NULL),
('Mostafa Nasser',      '01010000011', 'Suez',         NULL),
('Robert Davis',        '01010000012', 'Damietta',     NULL),
('Mahmoud Salah',       '01010000013', 'Minya',        NULL),
('William Moore',       '01010000014', 'Fayoum',       NULL),
('Amr Tarek',           '01010000015', 'Qena',         NULL),
('Christopher Taylor', '01010000016', 'Aswan',        NULL),
('Hassan Samir',        '01010000017', 'Beni Suef',    NULL),
('Joseph Anderson',     '01010000018', 'Hurghada',     NULL),
('Ibrahim Fathy',       '01010000019', 'Sohag',        NULL),
('Matthew Thomas',      '01010000020', 'Shibin El Kom',NULL),
('Ali Hamed',           '01010000021', 'Kafr El Sheikh',NULL),
('Andrew Jackson',      '01010000022', 'Arish',        NULL),
('Tamer Mohamed',       '01010000023', 'Damanhur',     NULL),
('Anthony White',       '01010000024', 'Banha',        NULL),
('Sherif Magdy',        '01010000025', 'Mahalla',      NULL),
('Ryan Martin',         '01010000026', 'Minuf',        NULL),
('Islam Essam',         '01010000027', '6th October',  NULL),
('Benjamin Clark',      '01010000028', 'New Cairo',    NULL),
('Ahmed ElSayed',       '01010000029', 'Nasr City',    NULL),
('Alexander Lewis',     '01010000030', 'Shebin',       NULL);
GO



USE [SmartPOSDb]
GO

/*==============================================================================
    Seed : Users (30 Records)
    Status:
        1 - Active     (1..20)
        2 - Inactive   (21..25)
        3 - Deleted    (26..30)
==============================================================================*/

INSERT INTO dbo.Users
(
    Id,
    UserName,
    PasswordHash,
    Role,
    Permissions,
    Status
)
VALUES 
 
(3 ,'user3' ,'$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',3,15,1),
(4 ,'user4' ,'$2a$11$wHbQh7yncTt8k9cjGPq/UejPPzaqQNUqTI78tuOSOL3UmjDs6mySC',3,15,1),
(5 ,'user5' ,'$2a$11$qnWnUE9/4q28wyud/jAbh.VAIPAlSxYs2TiOm3pxQrAMiX4GgxM/2',2,63,1),
(6 ,'user6' ,'$2a$11$HrpwYKBXogxxTJCK4cueXOA/.L.6KQ30AShvmS7JWz6d1I39hPqri',3,15,1),
(7 ,'user7' ,'$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',3,15,1),
(8 ,'user8' ,'$2a$11$wHbQh7yncTt8k9cjGPq/UejPPzaqQNUqTI78tuOSOL3UmjDs6mySC',2,63,1),
(9 ,'user9' ,'$2a$11$qnWnUE9/4q28wyud/jAbh.VAIPAlSxYs2TiOm3pxQrAMiX4GgxM/2',3,15,1),
(10,'user10','$2a$11$HrpwYKBXogxxTJCK4cueXOA/.L.6KQ30AShvmS7JWz6d1I39hPqri',3,15,1),

(11,'user11','$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',2,63,1),
(12,'user12','$2a$11$wHbQh7yncTt8k9cjGPq/UejPPzaqQNUqTI78tuOSOL3UmjDs6mySC',3,15,1),
(13,'user13','$2a$11$qnWnUE9/4q28wyud/jAbh.VAIPAlSxYs2TiOm3pxQrAMiX4GgxM/2',3,15,1),
(14,'user14','$2a$11$HrpwYKBXogxxTJCK4cueXOA/.L.6KQ30AShvmS7JWz6d1I39hPqri',2,63,1),
(15,'user15','$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',3,15,1),
(16,'user16','$2a$11$wHbQh7yncTt8k9cjGPq/UejPPzaqQNUqTI78tuOSOL3UmjDs6mySC',3,15,1),
(17,'user17','$2a$11$qnWnUE9/4q28wyud/jAbh.VAIPAlSxYs2TiOm3pxQrAMiX4GgxM/2',2,63,1),
(18,'user18','$2a$11$HrpwYKBXogxxTJCK4cueXOA/.L.6KQ30AShvmS7JWz6d1I39hPqri',3,15,1),
(19,'user19','$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',3,15,1),
(20,'user20','$2a$11$wHbQh7yncTt8k9cjGPq/UejPPzaqQNUqTI78tuOSOL3UmjDs6mySC',3,15,1), 

(21,'user21','$2a$11$qnWnUE9/4q28wyud/jAbh.VAIPAlSxYs2TiOm3pxQrAMiX4GgxM/2',2,63,2),
(22,'user22','$2a$11$HrpwYKBXogxxTJCK4cueXOA/.L.6KQ30AShvmS7JWz6d1I39hPqri',3,15,2),
(23,'user23','$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',3,15,2),
(24,'user24','$2a$11$wHbQh7yncTt8k9cjGPq/UejPPzaqQNUqTI78tuOSOL3UmjDs6mySC',2,63,2),
(25,'user25','$2a$11$qnWnUE9/4q28wyud/jAbh.VAIPAlSxYs2TiOm3pxQrAMiX4GgxM/2',3,15,2), 

(26,'user26','$2a$11$HrpwYKBXogxxTJCK4cueXOA/.L.6KQ30AShvmS7JWz6d1I39hPqri',3,15,3),
(27,'user27','$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',2,63,3),
(28,'user28','$2a$11$wHbQh7yncTt8k9cjGPq/UejPPzaqQNUqTI78tuOSOL3UmjDs6mySC',3,15,3),
(29,'user29','$2a$11$qnWnUE9/4q28wyud/jAbh.VAIPAlSxYs2TiOm3pxQrAMiX4GgxM/2',3,15,3),
(30,'user30','$2a$11$HrpwYKBXogxxTJCK4cueXOA/.L.6KQ30AShvmS7JWz6d1I39hPqri',2,63,3);
GO