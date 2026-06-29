USE Student_database
GO

--Заполнение таблицы студентов
INSERT INTO Student(StudentID, StudentFIO, Students_age, Students_date_of_birth, Educational_institution, School_class, series_and_number_of_the_childs_document, issued_by_whom, Date_of_issue, Childs_SNILS, Additional_Education_certificate_number, Preventive_accounting)
VALUES (1, 'Артем Агаджанян Арамнович', 9, '2016-12-27', 'Гимназия', '2', '66 ИО 0771033', '-', '2017-01-16', '20909659991', '0', 'Нет');
INSERT INTO Student(StudentID, StudentFIO, Students_age, Students_date_of_birth, Educational_institution, School_class, series_and_number_of_the_childs_document, issued_by_whom, Date_of_issue, Childs_SNILS, Additional_Education_certificate_number, Preventive_accounting)
VALUES (2, 'Минаев Никита Дмитриевич', 10, '15.06.2015', '1', '4Б', '2-НА 697626', 'Отд. ЗАГС адм-ии Кирж-ого р-на Влад-ой обл', '4.07.2025', '18945475232', '3308152715', 'Нет');



--Заполнение таблицы с родителями
INSERT INTO Parents_of_students(ParentsID, Father, Place_of_work_Father, Post_Father, Education_level_Father, Mother, Place_of_work_Mother, Post_Mother, Education_level_Mother, Home_address, Phone_number)
VALUES (1, 'Агаджанан Араик Гензелович', '-', '-', '-', 'Мнацананян Анниан Андраниновна', 'Мастер Монтажа', '-', 'Среднее образование', 'Красный октябрь Д4', '89056143214');
INSERT INTO Parents_of_students(ParentsID, Father, Place_of_work_Father, Post_Father, Education_level_Father, Mother, Place_of_work_Mother, Post_Mother, Education_level_Mother, Home_address, Phone_number)
VALUES (2, 'Минаев Дмитрий Викторович', 'МБУК "КРИК" и "ХМ"','Директор', 'Высшее', 'Минаева Елена Викторовна', 'МБУК "КРИК" и "ХМ"', 'Зав. отделом', 'Среднее', 'г. Киржач мкр КР Октябрь ул. Южный 8 24', '89209285020');


--Заполнение направления
INSERT INTO Direction(DirectionID, StudentID, Course_duration, Beginning_of_the_course, End_of_the_course, AllDirectionID)
VALUES (1, 1, 'Программирование на языке Python', '2 месяца', '2026-06-17', '2026-08-17', 1);
INSERT INTO Direction(DirectionID, StudentID, Course_duration, Beginning_of_the_course, End_of_the_course, AllDirectionID)
VALUES (2, 2, '170 часов', '2026-06-17', '2026-08-17', 1);

INSERT INTO All_Directions (AllDirectionID, Name_Direction, Type_Direction, DirectionType)
VALUES 
(1, 'Программирование на языке Python', 'Базовый', 'Программирование на Python'),
(2, 'Программирование на языке Python', 'Продвинутый', 'Программирование на Python'),
(3, 'Мобильная разработка', NULL, 'Мобильная разработка'),
(4, 'Кибергигиена и работа с большими данными', NULL, 'Кибергигиена'),
(5, 'Основы программирования на языке Java', 'Начальный', 'Программирование на java'),
(6, 'Основы программирования на языке Java', 'Базовый', 'Программирование на java'),
(7, 'Основы программирования на языке Java', 'Продвинутый', 'Программирование на java'),
(8, 'Системное администрирование', 'Начальный', 'Системное администрирование'),
(9, 'Системное администрирование', 'Базовый', 'Системное администрирование'),
(10, 'Системное администрирование', 'Продвинутый', 'Системное администрирование'),
(11, 'Системное администрирование', 'Пользователь ПК', 'Системное администрирование'),
(12, 'Системное администрирование', 'WordPress', 'Системное администрирование'),
(13, 'Программирование роботов', 'Начальный', 'Программирование роботов'),
(14, 'Программирование роботов', 'Базовый', 'Программирование роботов'),
(15, 'Программирование роботов', 'Продвинутый', 'Программирование роботов'),
(16, 'Программирование роботов', 'Scratch', 'Программирование роботов'),
(17, 'Программирование роботов', '3D моделирование', 'Программирование роботов');
GO
