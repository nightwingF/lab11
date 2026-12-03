USE master;
GO
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'Lab10DB')
    CREATE DATABASE Lab10DB;
GO
USE Lab10DB;
GO


IF OBJECT_ID('dbo.orderline', 'U') IS NOT NULL DROP TABLE dbo.orderline;
IF OBJECT_ID('dbo.bookorder', 'U') IS NOT NULL DROP TABLE dbo.bookorder;
IF OBJECT_ID('dbo.book',      'U') IS NOT NULL DROP TABLE dbo.book;
IF OBJECT_ID('dbo.usertable', 'U') IS NOT NULL DROP TABLE dbo.usertable;
GO


CREATE TABLE [dbo].[usertable] (
    [Id]       INT          IDENTITY (1, 1) NOT NULL,
    [username] VARCHAR (50) NULL,
    [userpass] VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

INSERT INTO usertable (username, userpass) VALUES
('ahmad', '1234'),
('sara',  '1234'),
('aiman', 'aiman123');


CREATE TABLE [dbo].[book] (
    [Id]           INT          IDENTITY (1, 1) NOT NULL,
    [title]        VARCHAR (50) NULL,
    [description]  VARCHAR (50) NULL,
    [price]        INT          NULL,
    [bookquantity] INT,
    [cata]         INT          NULL,
    [image]        VARCHAR (MAX) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[bookorder] (
    [Id]        INT          NOT NULL IDENTITY,
    [custname]  VARCHAR (50) NOT NULL,
    [orderdate] DATE         NOT NULL DEFAULT (getdate()),
    [total]     INT          NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[orderline] (
    [id]        INT          IDENTITY (1, 1) NOT NULL,
    [itemname]  VARCHAR (50) NOT NULL,
    [itemquant] INT          NOT NULL,
    [itemprice] INT          NOT NULL,
    [orderid]   INT          NOT NULL,
    PRIMARY KEY ([id])
);

-- cata: 1 Science, 2 Programming, 3 Math, 4 IT, 5 General, 6 Data
INSERT INTO book (title, description, price, bookquantity, cata, image) VALUES
('The Science Book',                    'Big ideas of science, simply explained',           90,  25, 1, 'book1.jpg'),
('The Science Book - Workbook',         'Exercises and review questions',                   60,  20, 1, 'book1.jpg'),
('Programming for Beginners',           'Learn to code by making little games',             120, 30, 2, 'book2.jpg'),
('Programming for Beginners - Workbook','Practice projects and solutions',                  80,  15, 2, 'book2.jpg'),
('The Maths Book',                      'Big ideas simply explained',                       100, 40, 3, 'book3.jpg'),
('The Maths Book - Workbook',           'Practice problems with answers',                   65,  12, 3, 'book3.jpg'),
('Mastering Information Technology',    'The language of modern IT for any career',         110, 18, 4, 'book4.jpg'),
('Mastering IT - Workbook',             'Quizzes and case studies',                         70,  22, 4, 'book4.jpg'),
('Wuthering Heights',                   'The classic novel by Emily Bronte',                100, 50, 5, 'book5.jpg'),
('Wuthering Heights - Study Guide',     'Themes, characters and summaries',                 55,  50, 5, 'book5.jpg'),
('Data - Harness Your Numbers',         'From uncertain to unstoppable',                    115, 16, 6, 'book6.jpg'),
('Data - Workbook',                     'Exercises (OUT OF STOCK)',                         60,  0,  6, 'book6.jpg');   -- stock 0 on purpose: used to test "out of stock"
GO

SELECT * FROM usertable;
SELECT * FROM book;