CREATE TABLE TblCategory (

CategoryId int primary key not null,
CategoryName nvarchar(30) not null,

)

Insert Into TblCategory(CategoryName) values
('Çorbalar'), ('Mezeler'), ('Pizzalar'), ('Hamburger'), ('Atýþtýrmalýk'), ('Çocuk Menüsü'), ('Öðrenci Menüsü')

CREATE TABLE TblProduct(

ProductId int primary key not null,
ProductName varchar(50) not null,
ProductPrice decimal(18,2) not null,
ProductStatus bit not null

)

Insert Into TblProduct(ProductName, ProductPrice, ProductStatus) values 
('Mercimek Çorbasý', '60', 1),
('Yayla Çorbasý', '65', 1),
('Tavuk Suyu Çorbasý', '80', 1),
('Spagetti', '80', 1),
('Steak Burger', '100', 1),
('Cheese Burger', '120', 1),
('Sütlaç', '40', 0),
('Profiterol', '35', 1),
('Köri Soslu Tavuk', '90', 1),
('Mantý', '85', 1)

CREATE TABLE TblOrder(

OrderId int primary key not null,
OrderCustomer varchar(50),
ProductCount tinyint,
ProductUnitPrice decimal(18,2),
TotalPrice decimal(18,2)

)


--Select * From TblCategory
--Select ProductName, ProductPrice From TblProduct
--Select * From TblProduct Where ProductName = 'Sütlaç'
--Select * From TblProduct Where ProductPrice < 80 and ProductStatus = 1
