USE Student_database
go

-- 1. Таблица обучающихся
CREATE TABLE Student(
	StudentID INT PRIMARY KEY,
	StudentFIO VARCHAR(250) NOT NULL,
	Students_age INT NOT NULL,
	Students_date_of_birth DATE NOT NULL, 
	Educational_institution VARCHAR(200),
	School_class VARCHAR(10) NOT NULL,
	series_and_number_of_the_childs_document VARCHAR(40) NOT NULL,
	issued_by_whom VARCHAR(MAX) NOT NULL,
	Date_of_issue DATE NOT NULL,
	Childs_SNILS VARCHAR(30) NOT NULL,
	Additional_Education_certificate_number VARCHAR(50) NOT NULL,
	Preventive_accounting VARCHAR(3)
);

-- 2. Таблица родителей
CREATE TABLE Parents_of_students(
	ParentsID INT PRIMARY KEY,
	StudentID INT REFERENCES Student(StudentID),
	Father VARCHAR(250) NULL,
	Place_of_work_Father VARCHAR(140) NULL,
	Post_Father VARCHAR(180) NULL,
	Education_level_Father VARCHAR(180) NULL,
	Mother VARCHAR(250) NULL,
	Place_of_work_Mother VARCHAR(140) NULL,
	Post_Mother VARCHAR(180) NULL,
	Education_level_Mother VARCHAR(180) NULL,
	Home_address VARCHAR(MAX) NOT NULL,
	Phone_number VARCHAR(30) NOT NULL
);

-- 3. Таблица направлений
CREATE TABLE All_Directions (
    AllDirectionID INT PRIMARY KEY, 
    Name_Direction VARCHAR(300) NOT NULL,
    Type_Direction VARCHAR(100),
    DirectionType VARCHAR(200)
);

-- 4. Таблица выбранного направления 
CREATE TABLE Direction(
	DirectionID INT PRIMARY KEY,
	StudentID INT REFERENCES Student(StudentID),
	Course_duration VARCHAR(20) NOT NULL,
	Beginning_of_the_course DATE NOT NULL,
	End_of_the_course DATE NOT NULL,
	AllDirectionID INT REFERENCES All_Directions(AllDirectionID)
);