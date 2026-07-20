 USE [SmartPOSDb]
GO

/*==============================================================================
    Seed : People (30 Records)
==============================================================================*/


INSERT INTO dbo.People (FullName, Phone, Address) VALUES
('Ahmed Hassan',        '01010000001', 'Cairo'),
('John Smith',          '01010000002', 'Alexandria'   ),
('Mohamed Ali',         '01010000003', 'Giza'        ),
('Michael Johnson',     '01010000004', 'Mansoura'     ),
('Omar Khaled',         '01010000005', 'Tanta'       ),
('David Wilson',        '01010000006', 'Zagazig'      ),
('Youssef Ibrahim',     '01010000007', 'Asyut'        ),
('Daniel Brown',        '01010000008', 'Luxor'       ),
('Karim Adel',          '01010000009', 'Ismailia'     ),
('James Miller',        '01010000010', 'Port Said'   ),
('Mostafa Nasser',      '01010000011', 'Suez'     ),
('Robert Davis',        '01010000012', 'Damietta'     ),
('Mahmoud Salah',       '01010000013', 'Minya'      ),
('William Moore',       '01010000014', 'Fayoum'     ),
('Amr Tarek',           '01010000015', 'Qena'      ),
('Christopher Taylor', '01010000016', 'Aswan'     ),
('Hassan Samir',        '01010000017', 'Beni Suef'   ),
('Joseph Anderson',     '01010000018', 'Hurghada'     ),
('Ibrahim Fathy',       '01010000019', 'Sohag'       ),
('Matthew Thomas',      '01010000020', 'Shibin El Kom'),
('Ali Hamed',           '01010000021', 'Kafr El Sheikh' ),
('Andrew Jackson',      '01010000022', 'Arish'         ),
('Tamer Mohamed',       '01010000023', 'Damanhur'       ),
('Anthony White',       '01010000024', 'Banha'         ),
('Sherif Magdy',        '01010000025', 'Mahalla'        ),
('Ryan Martin',         '01010000026', 'Minuf'         ),
('Islam Essam',         '01010000027', '6th October'   ),
('Benjamin Clark',      '01010000028', 'New Cairo'      ),
('Ahmed ElSayed',       '01010000029', 'Nasr City'     ),
('Alexander Lewis',     '01010000030', 'Shebin'         );
GO

INSERT INTO dbo.People (FullName, Phone, Address   ) VALUES
('Ahmed Hassan',       '01010006001', 'Cairo'      ),
('Mohamed Ali',        '01010050002', 'Giza'        ),
('Omar Khaled',        '01010050003', 'Alexandria'   ),
('Mahmoud Adel',       '01010005004', 'Mansoura'   ),
('Youssef Tarek',      '01010005005', 'Tanta'     ),
('Mostafa Ahmed',      '01010055006', 'Zagazig'    ),
('Karim Samy',         '01015000007', 'Ismailia'     ),
('Amr Hossam',         '01010006008', 'Suez'       ),
('Ibrahim Nasser',     '01010050009', 'Port Said'    ),
('Hossam Fathy',       '01010040010', 'Asyut'    ),
('Sherif Gamal',       '01010000311', 'Sohag'     ),
('Ayman Salah',        '01010040012', 'Luxor'      ),
('Wael Mahmoud',       '01010300013', 'Aswan'      ),
('Tamer Magdy',        '01010040014', 'Fayoum'   ),
('Khaled Saeed',       '01010002015', 'Beni Suef'   ),
('Essam Farouk',       '01010002016', 'Damietta'    ),
('Ahmed Mostafa',      '01010010017', 'Minya'       ),
('Mohamed Samir',      '01010001118', 'Qena'       ),
('Omar Mahmoud',       '01010222019', 'Kafr El Sheikh'),
('Hassan Adel',        '01010002220', 'Hurghada'    ),
('Ali Ibrahim',        '01010022021', 'Sharm El Sheikh' ),
('Mina Nabil',         '01012000022', 'Cairo'        ),
('George Ramses',      '01010220023', 'Giza'         ),
('Bishoy Emad',        '01010110024', 'Alexandria'   ),
('Peter Youssef',      '01010031025', 'Mansoura'     ),
('Marina Atef',        '01010032026', 'Tanta'        ),
('Mariam Nader',       '01010033027', 'Zagazig'      ),
('Nourhan Ahmed',      '01010035028', 'Cairo'        ),
('Salma Mohamed',      '01010036029', 'Alexandria'   ),
('Farah Hany',         '01010037030', 'Giza'         );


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





/*==============================================================================
    Seed : CashSessions (30 Records) 
==============================================================================*/
USE [SmartPOSDb]
GO

SET IDENTITY_INSERT CashSessions OFF;
GO

INSERT INTO CashSessions
(
    UserId,
    BusinessDate,
    OpeningCash,
    CashierClosingCash,
    ManagerClosingCash,
    Status,
    OpenedAt,
    ClosedAt,
    ReviewedAt,
    ReviewedByUserId
)
VALUES
-- User 3
(3,'2026-06-01',1000,2540,2540,3,'2026-06-01 08:00','2026-06-01 18:00','2026-06-01 18:20',4),
(3,'2026-06-02',1200,2765,2765,3,'2026-06-02 08:00','2026-06-02 18:10','2026-06-02 18:25',4),
(3,'2026-06-03',1500,3150,3150,3,'2026-06-03 08:05','2026-06-03 18:05','2026-06-03 18:18',4),
(3,'2026-06-04',1100,2410,2410,3,'2026-06-04 08:00','2026-06-04 18:00','2026-06-04 18:15',4),
(3,'2026-06-05',900,2280,2280,3,'2026-06-05 08:10','2026-06-05 17:55','2026-06-05 18:10',4),
(3,'2026-06-06',1300,2975,2975,3,'2026-06-06 08:00','2026-06-06 18:20','2026-06-06 18:35',4),
(3,'2026-06-07',1000,2660,2660,3,'2026-06-07 08:00','2026-06-07 18:00','2026-06-07 18:20',4),
(3,'2026-06-08',1400,3290,3290,3,'2026-06-08 08:05','2026-06-08 18:10','2026-06-08 18:30',4),
(3,'2026-06-09',1250,3010,3010,3,'2026-06-09 08:00','2026-06-09 18:00','2026-06-09 18:15',4),
(3,'2026-06-10',1050,2475,2475,3,'2026-06-10 08:00','2026-06-10 18:00','2026-06-10 18:20',4),
(3,'2026-06-11',1150,2685,2685,3,'2026-06-11 08:00','2026-06-11 18:05','2026-06-11 18:18',4),
(3,'2026-06-12',1000,2590,2590,3,'2026-06-12 08:10','2026-06-12 18:00','2026-06-12 18:15',4),
(3,'2026-06-13',1350,3125,3125,3,'2026-06-13 08:00','2026-06-13 18:10','2026-06-13 18:25',4),
(3,'2026-06-14',1450,3360,3360,3,'2026-06-14 08:00','2026-06-14 18:00','2026-06-14 18:20',4),
(3,'2026-06-15',950,2190,2190,3,'2026-06-15 08:00','2026-06-15 17:50','2026-06-15 18:05',4),

-- User 4
(4,'2026-06-16',1000,2515,2515,3,'2026-06-16 08:00','2026-06-16 18:00','2026-06-16 18:20',3),
(4,'2026-06-17',1100,2680,2680,3,'2026-06-17 08:05','2026-06-17 18:05','2026-06-17 18:20',3),
(4,'2026-06-18',1250,2895,2895,3,'2026-06-18 08:00','2026-06-18 18:00','2026-06-18 18:15',3),
(4,'2026-06-19',900,2155,2155,3,'2026-06-19 08:10','2026-06-19 17:55','2026-06-19 18:10',3),
(4,'2026-06-20',1400,3310,3310,3,'2026-06-20 08:00','2026-06-20 18:10','2026-06-20 18:25',3),
(4,'2026-06-21',1300,3090,3090,3,'2026-06-21 08:00','2026-06-21 18:00','2026-06-21 18:20',3),
(4,'2026-06-22',1050,2480,2480,3,'2026-06-22 08:00','2026-06-22 18:05','2026-06-22 18:18',3),
(4,'2026-06-23',1200,2825,2825,3,'2026-06-23 08:00','2026-06-23 18:00','2026-06-23 18:15',3),
(4,'2026-06-24',1500,3475,3475,3,'2026-06-24 08:00','2026-06-24 18:15','2026-06-24 18:30',3),
(4,'2026-06-25',950,2230,2230,3,'2026-06-25 08:05','2026-06-25 17:55','2026-06-25 18:10',3),
(4,'2026-06-26',1000,2555,2555,3,'2026-06-26 08:00','2026-06-26 18:00','2026-06-26 18:20',3),
(4,'2026-06-27',1150,2710,2710,3,'2026-06-27 08:00','2026-06-27 18:05','2026-06-27 18:18',3),
(4,'2026-06-28',1350,3195,3195,3,'2026-06-28 08:00','2026-06-28 18:10','2026-06-28 18:25',3),
(4,'2026-06-29',1450,3410,3410,3,'2026-06-29 08:00','2026-06-29 18:00','2026-06-29 18:20',3) 
GO






/*==============================================================================
    Seed : Customers  
==============================================================================*/
USE [SmartPOSDb]
GO

INSERT INTO [dbo].[Customers] ([Id], [Notes])
VALUES
(34, NULL),
(35, N'يفضل عدم وضع أكياس بلاستيكية.'),
(36, NULL),
(37, N'عميل دائم - يمنح خصم 5% عند الطلبات الكبيرة.'),
(38, NULL),
(39, N'يفضل الدفع بالبطاقة.'),
(40, NULL),
(41, N'يرجى الاتصال قبل تجهيز الطلب.'),
(42, NULL),
(43, N'لا يضيف بصل أو ثوم في الطلبات.'),
(44, NULL),
(45, N'عميل VIP.'),
(46, NULL),
(47, N'يطلب فاتورة ضريبية دائمًا.'),
(48, NULL),
(49, N'التوصيل إلى البوابة الخلفية.'),
(50, NULL),
(51, N'يفضل استلام الطلب بنفسه.'),
(52, NULL),
(53, N'لا يتلقى مكالمات، التواصل عبر الرسائل فقط.'),
(54, NULL),
(55, N'عميل منتظم، يفضل نفس مندوب التوصيل.'),
(56, NULL),
(57, N'يرجى تغليف الطلب بعناية.'),
(58, NULL),
(59, N'يطلب شوكة وملاعق مع كل طلب.'),
(60, NULL),
(61, N'حساس من المكسرات.'),
(62, NULL),
(63, N'يفضل عدم التأخير بعد الساعة 9 مساءً.');
GO


/*==============================================================================
    Seed : Invoices -  30 RECORDS
==============================================================================*/

USE [SmartPOSDb]
GO

INSERT INTO [dbo].[Invoices]
(
    [SessionId],
    [InvoiceNumber],
    [BusinessDate],
    [UserId],
    [CustomerNameSnapshot],
    [CustomerPhoneSnapshot],
    [CustomerAddressSnapshot],
    [PaymentMethod],
    [SubTotal],
    [DiscountAmount],
    [DeliveryFee],
    [Total],
    [Status],
    [CustomerId]
)
VALUES
-- Session 1 (2026-06-01)
(1,1 ,'2026-06-01',4 ,NULL,NULL,NULL,1,180,10,0 ,170,2,NULL),
(1,2 ,'2026-06-01',5 ,'Ahmed Hassan','01010000001','Cairo',1,220,0 ,25,245,2,34),

-- Session 2 (2026-06-02)
(2,3 ,'2026-06-02',6 ,NULL,NULL,NULL,1,145,5 ,0 ,140,2,NULL),
(2,4 ,'2026-06-02',7 ,'Mohamed Ali','01010000002','Giza',1,260,10,30,280,2,35),

-- Session 3 (2026-06-03)
(3,5 ,'2026-06-03',8 ,'Omar Khaled','01010000003','Alexandria',1,310,20,35,325,2,36),
(3,6 ,'2026-06-03',9 ,NULL,NULL,NULL,1,125,0 ,0 ,125,2,NULL),

-- Session 4 (2026-06-04)
(4,7 ,'2026-06-04',10,'Mahmoud Adel','01010000004','Mansoura',1,270,20,25,275,2,37),
(4,8 ,'2026-06-04',11,NULL,NULL,NULL,1,210,15,0,195,2,NULL),

-- Session 5 (2026-06-05)
(5,9 ,'2026-06-05',12,'Youssef Tarek','01010000005','Tanta',1,340,20,40,360,2,38),
(5,10,'2026-06-05',13,NULL,NULL,NULL,1,180,0,0,180,2,NULL),

-- Session 6 (2026-06-06)
(6,11,'2026-06-06',14,'Mostafa Ahmed','01010000006','Zagazig',1,295,15,30,310,2,39),
(6,12,'2026-06-06',15,NULL,NULL,NULL,1,165,5,0,160,2,NULL),

-- Session 7 (2026-06-07)
(7,13,'2026-06-07',16,'Karim Samy','01010000007','Ismailia',1,380,30,35,385,2,40),
(7,14,'2026-06-07',17,NULL,NULL,NULL,1,220,10,0,210,2,NULL),

-- Session 8 (2026-06-08)
(8,15,'2026-06-08',18,'Amr Hossam','01010000008','Suez',1,260,0,20,280,2,41),
(8,16,'2026-06-08',19,NULL,NULL,NULL,1,190,10,0,180,2,NULL),

-- Session 9 (2026-06-09)
(9,17,'2026-06-09',20,'Ibrahim Nasser','01010000009','Port Said',1,415,15,40,440,2,42),
(9,18,'2026-06-09',4 ,NULL,NULL,NULL,1,130,0,0,130,2,NULL),

-- Session 10 (2026-06-10)
(10,19,'2026-06-10',5 ,'Hossam Fathy','01010000010','Asyut',1,280,20,30,290,2,43),
(10,20,'2026-06-10',6 ,NULL,NULL,NULL,1,175,5,0,170,2,NULL),

-- Session 11 (2026-06-11)
(11,21,'2026-06-11',7 ,'Sherif Gamal','01010000011','Sohag',1,230,10,20,240,2,44),
(11,22,'2026-06-11',8 ,NULL,NULL,NULL,1,155,5,0,150,2,NULL),

-- Session 12 (2026-06-12)
(12,23,'2026-06-12',9 ,'Ayman Salah','01010000012','Luxor',1,360,20,35,375,2,45),
(12,24,'2026-06-12',10,NULL,NULL,NULL,1,145,0,0,145,2,NULL),

-- Session 13 (2026-06-13)
(13,25,'2026-06-13',11,'Wael Mahmoud','01010000013','Aswan',1,275,15,25,285,2,46),
(13,26,'2026-06-13',12,NULL,NULL,NULL,1,185,10,0,175,2,NULL),

-- Session 14 (2026-06-14)
(14,27,'2026-06-14',13,'Tamer Magdy','01010000014','Fayoum',1,305,5,30,330,2,47),
(14,28,'2026-06-14',14,NULL,NULL,NULL,1,210,10,0,200,2,NULL),

-- Session 15 (2026-06-15)
(15,29,'2026-06-15',15,'Khaled Saeed','01010000015','Beni Suef',1,330,30,40,340,2,48),
(15,30,'2026-06-15',16,NULL,NULL,NULL,1,190,15,0,175,2,NULL)



/*==============================================================================
    Seed : AuditLogs  
==============================================================================*/

USE [SmartPOSDb]
GO
            INSERT INTO dbo.AuditLogs
            (
                Action,
                Severity,
                EntityName,
                EntityId,
                Details,
                CreatedAt,
                ReviewedByUserId,
                CreatedByUserId,
                ReviewedAt
            )
VALUES
(3, 2, NULL, NULL, N'Invalid password.', '2026-06-10 08:12:10', NULL, 3, NULL),
(3, 2, NULL, NULL, N'Invalid password.','2026-06-10 08:14:21',NULL,3,NULL),
(3, 2, NULL, NULL, N'Invalid password.','2026-06-10 08:16:05',NULL,3,NULL),
 3
(3, 2, NULL, NULL, N'Invalid password.','2026-06-11 09:02:33',NULL,4,NULL),
(3, 2, NULL, NULL, N'Invalid password.','2026-06-11 09:03:45',NULL,4,NULL),
(3, 2, NULL, NULL, N'Invalid password.','2026-06-11 09:05:01',NULL,4,NULL),
(3, 2, NULL, NULL, N'Invalid password.','2026-06-11 09:06:18',NULL,4,NULL),
 3
(3, 2, NULL, NULL, N'User account is inactive.','2026-06-12 10:10:44',NULL,5,NULL),
(3, 2, NULL, NULL, N'User account is inactive.','2026-06-12 10:12:07',NULL,5,NULL),
 3
(3, 2, NULL, NULL, N'Invalid password.','2026-06-13 11:45:10',NULL,6,NULL),
 3
(3, 2, NULL, NULL, N'Invalid password.','2026-06-14 12:01:33',NULL,7,NULL),
(3, 2, NULL, NULL, N'Invalid password.','2026-06-14 12:04:52',NULL,7,NULL),
 3
(3, 2, NULL, NULL, N'User does not exist.','2026-06-15 13:22:15',NULL,8,NULL),
 3
(3, 2, NULL, NULL, N'Invalid password.','2026-06-16 14:30:40',NULL,9,NULL),
 3
(3, 2, NULL, NULL, N'Too many failed login attempts.','2026-06-17 15:11:18',NULL,3,NULL);
            GO



/*==============================================================================
    Seed : Categories  
==============================================================================*/

USE [SmartPOSDb]
GO

INSERT INTO [dbo].[Categories]
(
    [Name],
    [DisplayOrder],
    [Status]
)
VALUES
(N'Beverages',               1, 1),
(N'Dairy Products',          2, 1),
(N'Bakery',                  3, 1),
(N'Snacks',                  4, 1),
(N'Frozen Foods',            5, 1),
(N'Fresh Fruits',            6, 1),
(N'Fresh Vegetables',        7, 1),
(N'Meat & Poultry',          8, 1),
(N'Seafood',                 9, 1),
(N'Rice & Pasta',           10, 1),
(N'Canned Foods',           11, 1),
(N'Breakfast',              12, 1),
(N'Cooking Oils',           13, 1),
(N'Spices & Seasonings',    14, 1),
(N'Sweets & Chocolate',     15, 1),
(N'Baby Products',          16, 1),
(N'Personal Care',          17, 1),
(N'Cleaning Supplies',      18, 1),
(N'Paper Products',         19, 1),
(N'Pet Supplies',           20, 1),

-- Inactive
(N'Stationery',             21, 2),
(N'Toys',                   22, 2),
(N'Seasonal Products',      23, 2),
(N'Party Supplies',         24, 2),

-- Deleted
(N'Video Games',            25, 3),
(N'DVD & Blu-ray',          26, 3);
GO







/*==============================================================================
    Seed : Products   
==============================================================================*/
USE [SmartPOSDb]
GO

INSERT INTO dbo.Products
(CategoryId, Name, DisplayOrder, Status)
VALUES
-- 1. Beverages
(1, N'Coca-Cola 330ml',                 1, 1),
(1, N'Pepsi 330ml',                     2, 1),
(1, N'Orange Juice 1L',                 3, 1),

-- 2. Dairy Products
(2, N'Fresh Milk 1L',                   1, 1),
(2, N'Cheddar Cheese 500g',             2, 1),
(2, N'Greek Yogurt',                    3, 1),

-- 3. Bakery
(3, N'White Bread',                     1, 1),
(3, N'Toast Bread',                     2, 1),
(3, N'Croissant',                       3, 1),

-- 4. Snacks
(4, N'Potato Chips',                    1, 1),
(4, N'Nachos',                          2, 1),
(4, N'Popcorn',                         3, 1),

-- 5. Frozen Foods
(5, N'Frozen French Fries',             1, 1),
(5, N'Frozen Mixed Vegetables',         2, 1),
(5, N'Frozen Chicken Nuggets',          3, 1),

-- 6. Fresh Fruits
(6, N'Bananas',                         1, 1),
(6, N'Apples',                          2, 1),
(6, N'Oranges',                         3, 1),

-- 7. Fresh Vegetables
(7, N'Tomatoes',                        1, 1),
(7, N'Cucumbers',                       2, 1),
(7, N'Potatoes',                        3, 1),

-- 8. Meat & Poultry
(8, N'Chicken Breast',                  1, 1),
(8, N'Beef Steak',                      2, 1),
(8, N'Minced Beef',                     3, 1),

-- 9. Seafood
(9, N'Shrimp',                          1, 1),
(9, N'Salmon Fillet',                   2, 1),
(9, N'Tuna',                            3, 1),

-- 10. Rice & Pasta
(10, N'Basmati Rice 5kg',               1, 1),
(10, N'Spaghetti',                      2, 1),
(10, N'Penne Pasta',                    3, 1),

-- 11. Canned Foods
(11, N'Canned Tuna',                    1, 1),
(11, N'Canned Corn',                    2, 1),
(11, N'Baked Beans',                    3, 1),

-- 12. Breakfast
(12, N'Corn Flakes',                    1, 1),
(12, N'Oats',                           2, 1),
(12, N'Honey',                          3, 1),

-- 13. Cooking Oils
(13, N'Sunflower Oil 1L',               1, 1),
(13, N'Olive Oil 500ml',                2, 1),
(13, N'Corn Oil 1L',                    3, 1),

-- 14. Spices & Seasonings
(14, N'Salt',                           1, 1),
(14, N'Black Pepper',                   2, 1),
(14, N'Cumin',                          3, 1),

-- 15. Sweets & Chocolate
(15, N'Dairy Milk Chocolate',           1, 1),
(15, N'KitKat',                         2, 1),
(15, N'Cookies',                        3, 1),

-- 16. Baby Products
(16, N'Baby Diapers Size 4',            1, 1),
(16, N'Baby Shampoo',                   2, 1),
(16, N'Baby Wipes',                     3, 1),

-- 17. Personal Care
(17, N'Toothpaste',                     1, 1),
(17, N'Shampoo',                        2, 1),
(17, N'Shower Gel',                     3, 1),

-- 18. Cleaning Supplies
(18, N'Dishwashing Liquid',             1, 1),
(18, N'Floor Cleaner',                  2, 1),
(18, N'Laundry Detergent',              3, 1),

-- 19. Paper Products
(19, N'Tissue Box',                     1, 1),
(19, N'Toilet Paper',                   2, 1),
(19, N'Kitchen Towels',                 3, 1),

-- 20. Pet Supplies
(20, N'Cat Food',                       1, 1),
(20, N'Dog Food',                       2, 1),
(20, N'Cat Litter',                     3, 1),

-- 21. Stationery (Inactive)
(21, N'Notebook A4',                    1, 2),
(21, N'Blue Pen',                       2, 2),

-- 22. Toys (Inactive)
(22, N'Teddy Bear',                     1, 2),
(22, N'Building Blocks',                2, 2),

-- 23. Seasonal Products (Inactive)
(23, N'Ramadan Lantern',                1, 2),
(23, N'Christmas Decoration',           2, 2),

-- 24. Party Supplies (Inactive)
(24, N'Birthday Balloons',              1, 2),
(24, N'Birthday Candles',               2, 2),

-- 25. Video Games (Deleted)
(25, N'PlayStation Game',               1, 3),

-- 26. DVD & Blu-ray (Deleted)
(26, N'Action Movie Blu-ray',           1, 3);
GO






/*==============================================================================
    Seed : ProductVariants   
==============================================================================*/

USE [SmartPOSDb]
GO

INSERT INTO dbo.ProductVariants
(
    ProductId,
    Name,
    Barcode,
    SellingPrice,
    CostPrice,
    IsTracked,
    Quantity,
    MinimumQuantity,
    Status
)
VALUES

-- Product 1 : Coca-Cola 330ml
(1,N'330 ml','100000000001',15.00,10.00,1,50,10,1),
(1,N'500 ml','100000000002',20.00,14.00,1,8,10,1),
(1,N'1 L','100000000003',30.00,22.00,1,25,8,1),

-- Product 2 : Pepsi 330ml
(2,N'330 ml','100000000004',15.00,10.00,1,45,10,1),
(2,N'500 ml','100000000005',20.00,14.00,1,10,10,1),
(2,N'1 L','100000000006',29.00,21.00,1,5,8,1),

-- Product 3 : Orange Juice 1L
(3,N'1 L','100000000007',42.00,31.00,1,18,6,1),
(3,N'2 L','100000000008',70.00,55.00,1,4,5,1),

-- Product 4 : Fresh Milk 1L
(4,N'500 ml','100000000009',20.00,15.00,1,30,8,1),
(4,N'1 L','100000000010',36.00,28.00,1,6,8,1),

-- Product 5 : Cheddar Cheese 500g
(5,N'250 g','100000000011',45.00,33.00,1,20,5,1),
(5,N'500 g','100000000012',82.00,65.00,1,3,5,1),

-- Product 6 : Greek Yogurt
(6,N'170 g','100000000013',18.00,12.00,1,40,10,1),
(6,N'500 g','100000000014',45.00,34.00,1,15,5,1),

-- Product 7 : White Bread
(7,N'Regular','100000000015',18.00,12.00,1,25,10,1),
(7,N'Large','100000000016',24.00,16.00,1,7,10,1),

-- Product 8 : Toast Bread
(8,N'Brown','100000000017',28.00,20.00,1,18,5,1),
(8,N'White','100000000018',26.00,19.00,1,5,5,1),

-- Product 9 : Croissant
(9,N'Butter','100000000019',16.00,10.00,1,35,10,1),
(9,N'Chocolate','100000000020',18.00,12.00,1,8,10,1),

-- Product 10 : Potato Chips
(10,N'40 g','100000000021',12.00,8.00,1,60,15,1),
(10,N'90 g','100000000022',22.00,15.00,1,12,12,1),
(10,N'Family Size','100000000023',38.00,28.00,1,4,8,1);

GO


INSERT INTO dbo.ProductVariants
(
    ProductId,
    Name,
    Barcode,
    SellingPrice,
    CostPrice,
    IsTracked,
    Quantity,
    MinimumQuantity,
    Status
)
VALUES

-- Product 11 : Nachos
(11,N'Cheese','100000000024',18.00,12.00,1,22,8,1),
(11,N'Spicy','100000000025',18.00,12.00,1,6,8,1),

-- Product 12 : Popcorn
(12,N'Salted','100000000026',15.00,10.00,1,35,10,1),
(12,N'Butter','100000000027',18.00,12.00,1,9,10,1),

-- Product 13 : Frozen French Fries
(13,N'1 Kg','100000000028',65.00,48.00,1,14,5,1),
(13,N'2.5 Kg','100000000029',145.00,115.00,1,4,5,1),

-- Product 14 : Frozen Mixed Vegetables
(14,N'400 g','100000000030',38.00,28.00,1,18,5,1),
(14,N'1 Kg','100000000031',82.00,65.00,1,5,5,1),

-- Product 15 : Frozen Chicken Nuggets
(15,N'400 g','100000000032',72.00,56.00,1,20,6,1),
(15,N'900 g','100000000033',145.00,118.00,1,3,5,1),

-- Product 16 : Bananas
(16,N'Per Kg','100000000034',35.00,24.00,1,60,15,1),

-- Product 17 : Apples
(17,N'Red - Kg','100000000035',65.00,48.00,1,25,8,1),
(17,N'Green - Kg','100000000036',72.00,55.00,1,7,8,1),

-- Product 18 : Oranges
(18,N'Baladi - Kg','100000000037',28.00,18.00,1,40,10,1),
(18,N'Navel - Kg','100000000038',42.00,31.00,1,10,10,1),

-- Product 19 : Tomatoes
(19,N'Per Kg','100000000039',18.00,11.00,1,50,15,1),

-- Product 20 : Cucumbers
(20,N'Per Kg','100000000040',20.00,13.00,1,12,15,1);

GO



INSERT INTO dbo.ProductVariants
(
    ProductId,
    Name,
    Barcode,
    SellingPrice,
    CostPrice,
    IsTracked,
    Quantity,
    MinimumQuantity,
    Status
)
VALUES

-- Product 21 : Potatoes
(21,N'Per Kg','100000000041',18.00,11.00,1,80,20,1),

-- Product 22 : Chicken Breast
(22,N'500 g','100000000042',115.00,92.00,1,15,5,1),
(22,N'1 Kg','100000000043',220.00,180.00,1,4,5,1),

-- Product 23 : Beef Steak
(23,N'500 g','100000000044',185.00,150.00,1,8,5,1),
(23,N'1 Kg','100000000045',360.00,300.00,1,2,4,1),

-- Product 24 : Minced Beef
(24,N'500 g','100000000046',170.00,140.00,1,12,5,1),
(24,N'1 Kg','100000000047',330.00,275.00,1,5,5,1),

-- Product 25 : Shrimp
(25,N'Medium 500 g','100000000048',250.00,205.00,1,6,4,1),
(25,N'Large 1 Kg','100000000049',470.00,390.00,1,2,3,1),

-- Product 26 : Salmon Fillet
(26,N'500 g','100000000050',290.00,240.00,1,3,4,1),
(26,N'1 Kg','100000000051',560.00,470.00,1,1,2,1),

-- Product 27 : Tuna
(27,N'500 g','100000000052',165.00,132.00,1,10,5,1),
(27,N'1 Kg','100000000053',320.00,265.00,1,3,4,1),

-- Product 28 : Basmati Rice 5kg
(28,N'1 Kg','100000000054',78.00,62.00,1,35,10,1),
(28,N'5 Kg','100000000055',365.00,305.00,1,7,8,1),

-- Product 29 : Spaghetti
(29,N'400 g','100000000056',32.00,22.00,1,28,8,1),
(29,N'1 Kg','100000000057',68.00,52.00,1,6,8,1),

-- Product 30 : Penne Pasta
(30,N'400 g','100000000058',34.00,24.00,1,30,8,1),
(30,N'1 Kg','100000000059',70.00,55.00,1,5,8,1);

GO




INSERT INTO dbo.ProductVariants
(
    ProductId,
    Name,
    Barcode,
    SellingPrice,
    CostPrice,
    IsTracked,
    Quantity,
    MinimumQuantity,
    Status
)
VALUES

-- Product 31 : Canned Tuna
(31,N'140 g','100000000060',48.00,36.00,1,24,8,1),
(31,N'185 g','100000000061',60.00,45.00,1,7,8,1),

-- Product 32 : Canned Corn
(32,N'340 g','100000000062',26.00,18.00,1,35,10,1),
(32,N'Sweet Corn','100000000063',30.00,22.00,1,9,10,1),

-- Product 33 : Baked Beans
(33,N'400 g','100000000064',32.00,24.00,1,18,6,1),
(33,N'Spicy','100000000065',34.00,25.00,1,5,6,1),

-- Product 34 : Corn Flakes
(34,N'375 g','100000000066',78.00,60.00,1,20,5,1),
(34,N'750 g','100000000067',145.00,118.00,1,4,5,1),

-- Product 35 : Oats
(35,N'500 g','100000000068',58.00,44.00,1,22,6,1),
(35,N'1 Kg','100000000069',108.00,86.00,1,6,6,1),

-- Product 36 : Honey
(36,N'250 g','100000000070',78.00,60.00,1,15,5,1),
(36,N'500 g','100000000071',145.00,120.00,1,3,5,1),

-- Product 37 : Sunflower Oil 1L
(37,N'1 L','100000000072',88.00,72.00,1,25,8,1),
(37,N'2 L','100000000073',170.00,145.00,1,7,8,1),

-- Product 38 : Olive Oil 500ml
(38,N'500 ml','100000000074',180.00,150.00,1,12,5,1),
(38,N'1 L','100000000075',340.00,290.00,1,2,4,1),

-- Product 39 : Corn Oil 1L
(39,N'1 L','100000000076',82.00,68.00,1,30,10,1),
(39,N'2 L','100000000077',160.00,135.00,1,8,10,1),

-- Product 40 : Salt
(40,N'300 g','100000000078',12.00,7.00,1,50,15,1),
(40,N'1 Kg','100000000079',22.00,15.00,1,10,12,1);

GO



INSERT INTO dbo.ProductVariants
(
    ProductId,
    Name,
    Barcode,
    SellingPrice,
    CostPrice,
    IsTracked,
    Quantity,
    MinimumQuantity,
    Status
)
VALUES

-- Product 41 : Black Pepper
(41,N'100 g','100000000080',28.00,18.00,1,20,5,1),
(41,N'250 g','100000000081',58.00,42.00,1,5,5,1),

-- Product 42 : Cumin
(42,N'100 g','100000000082',24.00,16.00,1,25,6,1),
(42,N'250 g','100000000083',52.00,38.00,1,4,6,1),

-- Product 43 : Dairy Milk Chocolate
(43,N'45 g','100000000084',22.00,15.00,1,40,10,1),
(43,N'90 g','100000000085',40.00,30.00,1,8,10,1),

-- Product 44 : KitKat
(44,N'2 Finger','100000000086',18.00,12.00,1,35,10,1),
(44,N'4 Finger','100000000087',32.00,23.00,1,10,10,1),

-- Product 45 : Cookies
(45,N'Chocolate','100000000088',30.00,22.00,1,18,6,1),
(45,N'Butter','100000000089',30.00,22.00,1,6,6,1),

-- Product 46 : Baby Diapers Size 4
(46,N'32 Pieces','100000000090',235.00,195.00,1,15,5,1),
(46,N'64 Pieces','100000000091',445.00,375.00,1,3,5,1),

-- Product 47 : Baby Shampoo
(47,N'200 ml','100000000092',78.00,58.00,1,20,5,1),
(47,N'400 ml','100000000093',145.00,115.00,1,5,5,1),

-- Product 48 : Baby Wipes
(48,N'72 Sheets','100000000094',48.00,35.00,1,28,8,1),
(48,N'120 Sheets','100000000095',72.00,56.00,1,7,8,1),

-- Product 49 : Toothpaste
(49,N'75 ml','100000000096',42.00,30.00,1,24,8,1),
(49,N'125 ml','100000000097',62.00,46.00,1,8,8,1),

-- Product 50 : Shampoo
(50,N'250 ml','100000000098',85.00,65.00,1,18,6,1),
(50,N'500 ml','100000000099',155.00,122.00,1,3,6,1);

GO