-- Datos ficticios para probar SocialSchool: 50 deportistas y 15 escuelas.
--
-- Requisitos:
--   * Esquema actualizado (migraciones AddAthleteSportRelation y SeedSkillsCatalog aplicadas).
--   * Catálogo de deportes sembrado por SeedSportsCatalog; los identificadores de deporte
--     usados aquí son los de esa semilla (Skate, Surf, Snowboard, BMX, Parkour, Escalada).
--   * Catálogo de maniobras sembrado por SeedSkillsCatalog; las maniobras declaradas se
--     resuelven por deporte contra él, no las inserta este script.
--
-- Uso único: los deportistas y las escuelas llevan identificadores fijos y los enlaces y
-- servicios usan UUID(), así que volver a ejecutarlo choca con los índices únicos.
--
-- Totales: 65 filas en Users (50 deportistas + 15 escuelas), 50 en Athletes, 15 en Schools,
-- 78 en AthleteSports, 30 en SchoolServices, 219 en AthleteSkills, 12 en Friendships,
-- 17 en SchoolAttendances y 126 en Ratings.

START TRANSACTION;

-- Deportes del catálogo (referencia, ya existen en la base de datos):
--   1 Skate      a1b2c3d4-0001-4000-8000-000000000001
--   2 Surf       a1b2c3d4-0002-4000-8000-000000000002
--   3 Snowboard  a1b2c3d4-0003-4000-8000-000000000003
--   4 BMX        a1b2c3d4-0004-4000-8000-000000000004
--   5 Parkour    a1b2c3d4-0005-4000-8000-000000000005
--   6 Escalada   a1b2c3d4-0006-4000-8000-000000000006

-- 1. Cuentas de deportista (AccountType 0, AccountStatus 0).
INSERT INTO `Users` (`Id`, `Email`, `Nickname`, `AccountType`, `AccountStatus`, `IdentityProvider`, `ExternalIdentityId`, `PreferredLanguage`, `CreatedAt`, `DeletedAt`) VALUES
('a0000000-0000-4000-8000-000000000001', 'aitor.vazquez01@example.com',   'aitorvazquez01',   0, 0, 'keycloak', 'keycloak-athlete-01', 'es', '2026-02-03 09:15:00', NULL),
('a0000000-0000-4000-8000-000000000002', 'lucia.ferrer02@example.com',    'luciaferrer02',    0, 0, 'keycloak', 'keycloak-athlete-02', 'es', '2026-02-04 11:40:00', NULL),
('a0000000-0000-4000-8000-000000000003', 'marcos.ibanez03@example.com',   'marcosibanez03',   0, 0, 'keycloak', 'keycloak-athlete-03', 'es', '2026-02-05 08:05:00', NULL),
('a0000000-0000-4000-8000-000000000004', 'nerea.solis04@example.com',     'nereasolis04',     0, 0, 'keycloak', 'keycloak-athlete-04', 'es', '2026-02-06 18:30:00', NULL),
('a0000000-0000-4000-8000-000000000005', 'diego.ramos05@example.com',     'diegoramos05',     0, 0, 'keycloak', 'keycloak-athlete-05', 'es', '2026-02-07 13:20:00', NULL),
('a0000000-0000-4000-8000-000000000006', 'alba.marquez06@example.com',    'albamarquez06',    0, 0, 'keycloak', 'keycloak-athlete-06', 'es', '2026-02-08 10:10:00', NULL),
('a0000000-0000-4000-8000-000000000007', 'ivan.cortes07@example.com',     'ivancortes07',     0, 0, 'keycloak', 'keycloak-athlete-07', 'es', '2026-02-09 16:45:00', NULL),
('a0000000-0000-4000-8000-000000000008', 'paula.rios08@example.com',      'paularios08',      0, 0, 'keycloak', 'keycloak-athlete-08', 'es', '2026-02-10 09:00:00', NULL),
('a0000000-0000-4000-8000-000000000009', 'sergio.nieto09@example.com',    'sergionieto09',    0, 0, 'keycloak', 'keycloak-athlete-09', 'es', '2026-02-11 12:25:00', NULL),
('a0000000-0000-4000-8000-000000000010', 'marta.lozano10@example.com',    'martalozano10',    0, 0, 'keycloak', 'keycloak-athlete-10', 'es', '2026-02-12 19:05:00', NULL),
('a0000000-0000-4000-8000-000000000011', 'hugo.salas11@example.com',      'hugosalas11',      0, 0, 'keycloak', 'keycloak-athlete-11', 'es', '2026-02-13 07:50:00', NULL),
('a0000000-0000-4000-8000-000000000012', 'elena.vidal12@example.com',     'elenavidal12',     0, 0, 'keycloak', 'keycloak-athlete-12', 'es', '2026-02-14 15:35:00', NULL),
('a0000000-0000-4000-8000-000000000013', 'raul.dominguez13@example.com',  'rauldominguez13',  0, 0, 'keycloak', 'keycloak-athlete-13', 'es', '2026-02-15 10:55:00', NULL),
('a0000000-0000-4000-8000-000000000014', 'carla.pena14@example.com',      'carlapena14',      0, 0, 'keycloak', 'keycloak-athlete-14', 'es', '2026-02-16 17:10:00', NULL),
('a0000000-0000-4000-8000-000000000015', 'oscar.herrero15@example.com',   'oscarherrero15',   0, 0, 'keycloak', 'keycloak-athlete-15', 'es', '2026-02-17 08:40:00', NULL),
('a0000000-0000-4000-8000-000000000016', 'irene.cabrera16@example.com',   'irenecabrera16',   0, 0, 'keycloak', 'keycloak-athlete-16', 'es', '2026-02-18 14:15:00', NULL),
('a0000000-0000-4000-8000-000000000017', 'pablo.serrano17@example.com',   'pabloserrano17',   0, 0, 'keycloak', 'keycloak-athlete-17', 'es', '2026-02-19 09:30:00', NULL),
('a0000000-0000-4000-8000-000000000018', 'julia.campos18@example.com',    'juliacampos18',    0, 0, 'keycloak', 'keycloak-athlete-18', 'es', '2026-02-20 11:05:00', NULL),
('a0000000-0000-4000-8000-000000000019', 'adrian.vega19@example.com',     'adrianvega19',     0, 0, 'keycloak', 'keycloak-athlete-19', 'es', '2026-02-21 16:20:00', NULL),
('a0000000-0000-4000-8000-000000000020', 'sara.molina20@example.com',     'saramolina20',     0, 0, 'keycloak', 'keycloak-athlete-20', 'es', '2026-02-22 07:35:00', NULL),
('a0000000-0000-4000-8000-000000000021', 'bruno.teixeira21@example.com',  'brunoteixeira21',  0, 0, 'keycloak', 'keycloak-athlete-21', 'pt', '2026-02-23 12:50:00', NULL),
('a0000000-0000-4000-8000-000000000022', 'ines.carvalho22@example.com',   'inescarvalho22',   0, 0, 'keycloak', 'keycloak-athlete-22', 'pt', '2026-02-24 18:00:00', NULL),
('a0000000-0000-4000-8000-000000000023', 'tomas.aguiar23@example.com',    'tomasaguiar23',    0, 0, 'keycloak', 'keycloak-athlete-23', 'pt', '2026-02-25 08:25:00', NULL),
('a0000000-0000-4000-8000-000000000024', 'camila.duarte24@example.com',   'camiladuarte24',   0, 0, 'keycloak', 'keycloak-athlete-24', 'pt', '2026-02-26 10:40:00', NULL),
('a0000000-0000-4000-8000-000000000025', 'martim.sousa25@example.com',    'martimsousa25',    0, 0, 'keycloak', 'keycloak-athlete-25', 'pt', '2026-02-27 15:55:00', NULL),
('a0000000-0000-4000-8000-000000000026', 'chloe.martin26@example.com',    'chloemartin26',    0, 0, 'keycloak', 'keycloak-athlete-26', 'fr', '2026-02-28 09:10:00', NULL),
('a0000000-0000-4000-8000-000000000027', 'lucas.bernard27@example.com',   'lucasbernard27',   0, 0, 'keycloak', 'keycloak-athlete-27', 'fr', '2026-03-01 13:45:00', NULL),
('a0000000-0000-4000-8000-000000000028', 'manon.petit28@example.com',     'manonpetit28',     0, 0, 'keycloak', 'keycloak-athlete-28', 'fr', '2026-03-02 17:20:00', NULL),
('a0000000-0000-4000-8000-000000000029', 'hugo.moreau29@example.com',     'hugomoreau29',     0, 0, 'keycloak', 'keycloak-athlete-29', 'fr', '2026-03-03 08:15:00', NULL),
('a0000000-0000-4000-8000-000000000030', 'lea.girard30@example.com',      'leagirard30',      0, 0, 'keycloak', 'keycloak-athlete-30', 'fr', '2026-03-04 11:30:00', NULL),
('a0000000-0000-4000-8000-000000000031', 'ximena.rojas31@example.com',    'ximenarojas31',    0, 0, 'keycloak', 'keycloak-athlete-31', 'es', '2026-03-05 16:05:00', NULL),
('a0000000-0000-4000-8000-000000000032', 'emiliano.cruz32@example.com',   'emilianocruz32',   0, 0, 'keycloak', 'keycloak-athlete-32', 'es', '2026-03-06 07:55:00', NULL),
('a0000000-0000-4000-8000-000000000033', 'valeria.nunez33@example.com',   'valerianunez33',   0, 0, 'keycloak', 'keycloak-athlete-33', 'es', '2026-03-07 12:10:00', NULL),
('a0000000-0000-4000-8000-000000000034', 'santiago.reyes34@example.com',  'santiagoreyes34',  0, 0, 'keycloak', 'keycloak-athlete-34', 'es', '2026-03-08 14:35:00', NULL),
('a0000000-0000-4000-8000-000000000035', 'renata.ibarra35@example.com',   'renataibarra35',   0, 0, 'keycloak', 'keycloak-athlete-35', 'es', '2026-03-09 09:50:00', NULL),
('a0000000-0000-4000-8000-000000000036', 'mateo.quiroga36@example.com',   'mateoquiroga36',   0, 0, 'keycloak', 'keycloak-athlete-36', 'es', '2026-03-10 18:25:00', NULL),
('a0000000-0000-4000-8000-000000000037', 'sofia.ferreyra37@example.com',  'sofiaferreyra37',  0, 0, 'keycloak', 'keycloak-athlete-37', 'es', '2026-03-11 08:45:00', NULL),
('a0000000-0000-4000-8000-000000000038', 'nicolas.paz38@example.com',     'nicolaspaz38',     0, 0, 'keycloak', 'keycloak-athlete-38', 'es', '2026-03-12 10:20:00', NULL),
('a0000000-0000-4000-8000-000000000039', 'julieta.sosa39@example.com',    'julietasosa39',    0, 0, 'keycloak', 'keycloak-athlete-39', 'es', '2026-03-13 15:40:00', NULL),
('a0000000-0000-4000-8000-000000000040', 'bruno.alvarez40@example.com',   'brunoalvarez40',   0, 0, 'keycloak', 'keycloak-athlete-40', 'es', '2026-03-14 07:15:00', NULL),
('a0000000-0000-4000-8000-000000000041', 'iker.etxeberria41@example.com',  'ikeretxeberria41', 0, 0, 'keycloak', 'keycloak-athlete-41', 'es', '2026-03-15 13:05:00', NULL),
('a0000000-0000-4000-8000-000000000042', 'ane.zubiaurre42@example.com',   'anezubiaurre42',   0, 0, 'keycloak', 'keycloak-athlete-42', 'es', '2026-03-16 16:35:00', NULL),
('a0000000-0000-4000-8000-000000000043', 'unai.arrieta43@example.com',    'unaiarrieta43',    0, 0, 'keycloak', 'keycloak-athlete-43', 'es', '2026-03-17 09:25:00', NULL),
('a0000000-0000-4000-8000-000000000044', 'lucia.barreiro44@example.com',  'luciabarreiro44',  0, 0, 'keycloak', 'keycloak-athlete-44', 'es', '2026-03-18 11:50:00', NULL),
('a0000000-0000-4000-8000-000000000045', 'marc.puig45@example.com',       'marcpuig45',       0, 0, 'keycloak', 'keycloak-athlete-45', 'es', '2026-03-19 14:05:00', NULL),
('a0000000-0000-4000-8000-000000000046', 'anna.serra46@example.com',      'annaserra46',      0, 0, 'keycloak', 'keycloak-athlete-46', 'es', '2026-03-20 08:30:00', NULL),
('a0000000-0000-4000-8000-000000000047', 'diego.caballero47@example.com', 'diegocaballero47', 0, 0, 'keycloak', 'keycloak-athlete-47', 'es', '2026-03-21 17:40:00', NULL),
('a0000000-0000-4000-8000-000000000048', 'noelia.ortiz48@example.com',    'noeliaortiz48',    0, 0, 'keycloak', 'keycloak-athlete-48', 'es', '2026-03-22 10:15:00', NULL),
('a0000000-0000-4000-8000-000000000049', 'ruben.alcaraz49@example.com',   'rubenalcaraz49',   0, 0, 'keycloak', 'keycloak-athlete-49', 'es', '2026-03-23 12:45:00', NULL),
('a0000000-0000-4000-8000-000000000050', 'clara.benitez50@example.com',   'clarabenitez50',   0, 0, 'keycloak', 'keycloak-athlete-50', 'es', '2026-03-24 18:10:00', NULL);

-- 2. Perfiles de deportista (mismo identificador que su cuenta).
INSERT INTO `Athletes` (`Id`, `FirstName`, `LastName`, `DateOfBirth`, `Country`, `City`, `ProfilePictureUrl`, `Biography`) VALUES
('a0000000-0000-4000-8000-000000000001', 'Aitor',    'Vázquez',    '1998-03-12', 'ES', 'Bilbao',                'https://picsum.photos/seed/athlete01/300/300', 'Empecé en el skatepark del barrio y ya no he parado. Suelo entrenar por las tardes.'),
('a0000000-0000-4000-8000-000000000002', 'Lucía',    'Ferrer',     '1995-07-04', 'ES', 'Valencia',              'https://picsum.photos/seed/athlete02/300/300', 'Surf en verano y piscina el resto del año.'),
('a0000000-0000-4000-8000-000000000003', 'Marcos',   'Ibáñez',     '1989-11-23', 'ES', 'Madrid',                NULL, 'BMX desde los quince. Doy alguna clase suelta los sábados.'),
('a0000000-0000-4000-8000-000000000004', 'Nerea',    'Solís',      '2000-01-30', 'ES', 'Santander',             'https://picsum.photos/seed/athlete04/300/300', 'Surf y snowboard. Paso el invierno entre la costa y la montaña.'),
('a0000000-0000-4000-8000-000000000005', 'Diego',    'Ramos',      '1992-05-18', 'ES', 'Zaragoza',              NULL, NULL),
('a0000000-0000-4000-8000-000000000006', 'Alba',     'Márquez',    '1997-09-09', 'ES', 'Sevilla',               'https://picsum.photos/seed/athlete06/300/300', 'Escalada en rocódromo entre semana y salidas a roca cuando el tiempo deja.'),
('a0000000-0000-4000-8000-000000000007', 'Iván',     'Cortés',     '1985-02-14', 'ES', 'Granada',               NULL, 'Snowboard desde hace veinte años.'),
('a0000000-0000-4000-8000-000000000008', 'Paula',    'Ríos',       '1999-06-21', 'ES', 'A Coruña',              'https://picsum.photos/seed/athlete08/300/300', 'Surf en invierno, cuando el agua está fría y hay menos gente.'),
('a0000000-0000-4000-8000-000000000009', 'Sergio',   'Nieto',      '1990-12-02', 'ES', 'Madrid',                'https://picsum.photos/seed/athlete09/300/300', NULL),
('a0000000-0000-4000-8000-000000000010', 'Marta',    'Lozano',     '1994-08-27', 'ES', 'Barcelona',             NULL, 'Combinó escalada y parkour después de una lesión de rodilla.'),
('a0000000-0000-4000-8000-000000000011', 'Hugo',     'Salas',      '2001-04-05', 'ES', 'Bilbao',                'https://picsum.photos/seed/athlete11/300/300', 'Skate callejero.'),
('a0000000-0000-4000-8000-000000000012', 'Elena',    'Vidal',      '1993-10-11', 'ES', 'Vigo',                  'https://picsum.photos/seed/athlete12/300/300', 'Surf y snowboard según la temporada.'),
('a0000000-0000-4000-8000-000000000013', 'Raúl',     'Domínguez',  '1987-03-19', 'ES', 'Málaga',                NULL, 'Surf de fondo en la playa de la ciudad.'),
('a0000000-0000-4000-8000-000000000014', 'Carla',    'Peña',       '1996-12-30', 'ES', 'Oviedo',                'https://picsum.photos/seed/athlete14/300/300', NULL),
('a0000000-0000-4000-8000-000000000015', 'Óscar',    'Herrero',    '1991-07-07', 'ES', 'Valladolid',            NULL, 'BMX y parkour.'),
('a0000000-0000-4000-8000-000000000016', 'Irene',    'Cabrera',    '2002-02-17', 'ES', 'Las Palmas',            'https://picsum.photos/seed/athlete16/300/300', 'Surf todos los días antes de clase.'),
('a0000000-0000-4000-8000-000000000017', 'Pablo',    'Serrano',    '1988-09-25', 'ES', 'Murcia',                NULL, NULL),
('a0000000-0000-4000-8000-000000000018', 'Julia',    'Campos',     '1999-11-08', 'ES', 'Alicante',              'https://picsum.photos/seed/athlete18/300/300', 'Temporada de nieve y el resto del año gimnasio.'),
('a0000000-0000-4000-8000-000000000019', 'Adrián',   'Vega',       '1984-06-13', 'ES', 'Pamplona',              NULL, 'Escalada clásica y algo de snowboard.'),
('a0000000-0000-4000-8000-000000000020', 'Sara',     'Molina',     '1997-01-22', 'ES', 'Córdoba',               'https://picsum.photos/seed/athlete20/300/300', 'Parkour en el casco antiguo.'),
('a0000000-0000-4000-8000-000000000021', 'Bruno',    'Teixeira',   '1992-04-16', 'PT', 'Lisboa',                'https://picsum.photos/seed/athlete21/300/300', 'Surf en Carcavelos y skate en el parque municipal.'),
('a0000000-0000-4000-8000-000000000022', 'Inês',     'Carvalho',   '1998-08-03', 'PT', 'Porto',                 NULL, 'Surf de invierno.'),
('a0000000-0000-4000-8000-000000000023', 'Tomás',    'Aguiar',     '1990-10-29', 'PT', 'Faro',                  'https://picsum.photos/seed/athlete23/300/300', NULL),
('a0000000-0000-4000-8000-000000000024', 'Camila',   'Duarte',     '2001-05-12', 'PT', 'Lisboa',                NULL, 'Escalada en bloque.'),
('a0000000-0000-4000-8000-000000000025', 'Martim',   'Sousa',      '1986-12-06', 'PT', 'Coimbra',               'https://picsum.photos/seed/athlete25/300/300', 'BMX desde la adolescencia.'),
('a0000000-0000-4000-8000-000000000026', 'Chloé',    'Martin',     '1995-03-24', 'FR', 'Biarritz',              'https://picsum.photos/seed/athlete26/300/300', 'Surf y snowboard, según donde sople el viento.'),
('a0000000-0000-4000-8000-000000000027', 'Lucas',    'Bernard',    '1993-09-02', 'FR', 'Lyon',                  NULL, 'Escalada en las calizas de la región.'),
('a0000000-0000-4000-8000-000000000028', 'Manon',    'Petit',      '2000-07-19', 'FR', 'Annecy',                'https://picsum.photos/seed/athlete28/300/300', 'Snowboard de freestyle.'),
('a0000000-0000-4000-8000-000000000029', 'Hugo',     'Moreau',     '1989-01-09', 'FR', 'Burdeos',               NULL, NULL),
('a0000000-0000-4000-8000-000000000030', 'Léa',      'Girard',     '1997-06-28', 'FR', 'Toulouse',              'https://picsum.photos/seed/athlete30/300/300', 'Parkour y escalada urbana.'),
('a0000000-0000-4000-8000-000000000031', 'Ximena',   'Rojas',      '1994-02-11', 'MX', 'Ciudad de México',      'https://picsum.photos/seed/athlete31/300/300', 'Skate y parkour en la ciudad.'),
('a0000000-0000-4000-8000-000000000032', 'Emiliano', 'Cruz',       '1991-08-15', 'MX', 'Guadalajara',           NULL, 'BMX.'),
('a0000000-0000-4000-8000-000000000033', 'Valeria',  'Núñez',      '2003-10-04', 'MX', 'Monterrey',             'https://picsum.photos/seed/athlete33/300/300', 'Surf los fines de semana.'),
('a0000000-0000-4000-8000-000000000034', 'Santiago', 'Reyes',      '1988-05-26', 'MX', 'Puebla',                NULL, 'Escalada de bloque.'),
('a0000000-0000-4000-8000-000000000035', 'Renata',   'Ibarra',     '1996-11-30', 'MX', 'Mérida',                'https://picsum.photos/seed/athlete35/300/300', NULL),
('a0000000-0000-4000-8000-000000000036', 'Mateo',    'Quiroga',    '1990-03-08', 'AR', 'Buenos Aires',          'https://picsum.photos/seed/athlete36/300/300', 'BMX y skate en el mismo parque.'),
('a0000000-0000-4000-8000-000000000037', 'Sofía',    'Ferreyra',   '1999-09-17', 'AR', 'Córdoba',               NULL, 'Parkour.'),
('a0000000-0000-4000-8000-000000000038', 'Nicolás',  'Paz',        '1985-04-21', 'AR', 'Rosario',               'https://picsum.photos/seed/athlete38/300/300', 'Escalada y snowboard en temporada.'),
('a0000000-0000-4000-8000-000000000039', 'Julieta',  'Sosa',       '2002-12-13', 'AR', 'Mendoza',               NULL, 'Snowboard en Las Leñas.'),
('a0000000-0000-4000-8000-000000000040', 'Bruno',    'Álvarez',    '1993-07-01', 'AR', 'Bariloche',             'https://picsum.photos/seed/athlete40/300/300', 'Snowboard y escalada de montaña.'),
('a0000000-0000-4000-8000-000000000041', 'Iker',     'Etxeberria', '1998-01-27', 'ES', 'San Sebastián',         'https://picsum.photos/seed/athlete41/300/300', 'Surf en Zurriola.'),
('a0000000-0000-4000-8000-000000000042', 'Ane',      'Zubiaurre',  '1995-05-06', 'ES', 'Bilbao',                NULL, 'Parkour y escalada.'),
('a0000000-0000-4000-8000-000000000043', 'Unai',     'Arrieta',    '1987-10-18', 'ES', 'Vitoria',               'https://picsum.photos/seed/athlete43/300/300', NULL),
('a0000000-0000-4000-8000-000000000044', 'Lucía',    'Barreiro',   '2000-03-03', 'ES', 'Santiago de Compostela', 'https://picsum.photos/seed/athlete44/300/300', 'Surf y escalada.'),
('a0000000-0000-4000-8000-000000000045', 'Marc',     'Puig',       '1992-11-12', 'ES', 'Girona',                NULL, 'Escalada deportiva.'),
('a0000000-0000-4000-8000-000000000046', 'Anna',     'Serra',      '1996-02-08', 'ES', 'Barcelona',             'https://picsum.photos/seed/athlete46/300/300', 'Skate y snowboard.'),
('a0000000-0000-4000-8000-000000000047', 'Diego',    'Caballero',  '1983-08-23', 'ES', 'Sevilla',               NULL, 'Parkour de toda la vida.'),
('a0000000-0000-4000-8000-000000000048', 'Noelia',   'Ortiz',      '2004-06-09', 'ES', 'Valencia',              'https://picsum.photos/seed/athlete48/300/300', 'Surf.'),
('a0000000-0000-4000-8000-000000000049', 'Rubén',    'Alcaraz',    '1991-12-21', 'ES', 'Murcia',                NULL, 'BMX y parkour.'),
('a0000000-0000-4000-8000-000000000050', 'Clara',    'Benítez',    '1997-04-14', 'ES', 'Cádiz',                 'https://picsum.photos/seed/athlete50/300/300', NULL);

-- 3. Cuentas de escuela (AccountType 1). Tres quedan pendientes de validación.
INSERT INTO `Users` (`Id`, `Email`, `Nickname`, `AccountType`, `AccountStatus`, `IdentityProvider`, `ExternalIdentityId`, `PreferredLanguage`, `CreatedAt`, `DeletedAt`) VALUES
('b0000000-0000-4000-8000-000000000001', 'info@clubskatebilbao.example',   'clubskatebilbao',  1, 0, 'keycloak', 'keycloak-school-01', 'es', '2026-01-12 09:00:00', NULL),
('b0000000-0000-4000-8000-000000000002', 'info@surfcantabria.example',     'surfcantabria',    1, 0, 'keycloak', 'keycloak-school-02', 'es', '2026-01-13 10:30:00', NULL),
('b0000000-0000-4000-8000-000000000003', 'info@pirineosnow.example',       'pirineosnow',      1, 1, 'keycloak', 'keycloak-school-03', 'es', '2026-01-14 11:15:00', NULL),
('b0000000-0000-4000-8000-000000000004', 'info@bmxmadrid.example',         'bmxmadrid',        1, 0, 'keycloak', 'keycloak-school-04', 'es', '2026-01-15 12:45:00', NULL),
('b0000000-0000-4000-8000-000000000005', 'info@parkourvalencia.example',   'parkourvalencia',  1, 0, 'keycloak', 'keycloak-school-05', 'es', '2026-01-16 08:20:00', NULL),
('b0000000-0000-4000-8000-000000000006', 'info@escaladagranada.example',   'escaladagranada',  1, 0, 'keycloak', 'keycloak-school-06', 'es', '2026-01-17 16:10:00', NULL),
('b0000000-0000-4000-8000-000000000007', 'info@surfcericeira.example',     'surfericeira',     1, 0, 'keycloak', 'keycloak-school-07', 'pt', '2026-01-18 09:35:00', NULL),
('b0000000-0000-4000-8000-000000000008', 'info@skateparkbarcelona.example', 'skateparkbarcelona', 1, 0, 'keycloak', 'keycloak-school-08', 'es', '2026-01-19 13:50:00', NULL),
('b0000000-0000-4000-8000-000000000009', 'info@montanahuesca.example',     'montanahuesca',    1, 1, 'keycloak', 'keycloak-school-09', 'es', '2026-01-20 10:05:00', NULL),
('b0000000-0000-4000-8000-000000000010', 'info@bmxporto.example',          'bmxporto',         1, 0, 'keycloak', 'keycloak-school-10', 'pt', '2026-01-21 14:40:00', NULL),
('b0000000-0000-4000-8000-000000000011', 'info@parkourlisboa.example',     'parkourlisboa',    1, 0, 'keycloak', 'keycloak-school-11', 'pt', '2026-01-22 08:55:00', NULL),
('b0000000-0000-4000-8000-000000000012', 'info@surfbiarritz.example',      'surfbiarritz',     1, 0, 'keycloak', 'keycloak-school-12', 'fr', '2026-01-23 17:25:00', NULL),
('b0000000-0000-4000-8000-000000000013', 'info@snowboardlyon.example',     'snowboardlyon',    1, 1, 'keycloak', 'keycloak-school-13', 'fr', '2026-01-24 11:30:00', NULL),
('b0000000-0000-4000-8000-000000000014', 'info@escaladamadrid.example',    'escaladamadrid',   1, 0, 'keycloak', 'keycloak-school-14', 'es', '2026-01-25 15:15:00', NULL),
('b0000000-0000-4000-8000-000000000015', 'info@skatevalencia.example',     'skatevalencia',    1, 0, 'keycloak', 'keycloak-school-15', 'es', '2026-01-26 09:45:00', NULL);

-- 4. Perfiles de escuela (mismo identificador que su cuenta, un solo deporte del catálogo).
INSERT INTO `Schools` (`Id`, `Name`, `LogoUrl`, `SportId`, `Description`, `Country`, `City`, `ContactEmail`, `Phone`, `Website`) VALUES
('b0000000-0000-4000-8000-000000000001', 'Club Skate Bilbao',          'https://picsum.photos/seed/school01/200/200', 'a1b2c3d4-0001-4000-8000-000000000001', 'Escuela de skate urbano con rampa cubierta y clases para todos los niveles.', 'ES', 'Bilbao',    'info@clubskatebilbao.example',   '+34 944 100 101', 'https://clubskatebilbao.example'),
('b0000000-0000-4000-8000-000000000002', 'Escuela de Surf Cantabria',  'https://picsum.photos/seed/school02/200/200', 'a1b2c3d4-0002-4000-8000-000000000002', 'Cursos de surf en El Sardinero durante todo el año.', 'ES', 'Santander', 'info@surfcantabria.example',     '+34 942 100 102', 'https://surfcantabria.example'),
('b0000000-0000-4000-8000-000000000003', 'Snow Academy Pirineo',       'https://picsum.photos/seed/school03/200/200', 'a1b2c3d4-0003-4000-8000-000000000003', 'Clases de snowboard y freestyle en el Pirineo aragonés.', 'ES', 'Jaca',      'info@pirineosnow.example',       '+34 974 100 103', 'https://pirineosnow.example'),
('b0000000-0000-4000-8000-000000000004', 'BMX Madrid Club',            'https://picsum.photos/seed/school04/200/200', 'a1b2c3d4-0004-4000-8000-000000000004', 'Pista de BMX y entrenamientos por grupos de edad.', 'ES', 'Madrid',    'info@bmxmadrid.example',         '+34 910 100 104', 'https://bmxmadrid.example'),
('b0000000-0000-4000-8000-000000000005', 'Parkour Valencia',           'https://picsum.photos/seed/school05/200/200', 'a1b2c3d4-0005-4000-8000-000000000005', 'Talleres de parkour y acondicionamiento en el antiguo cauce.', 'ES', 'Valencia',  'info@parkourvalencia.example',   '+34 960 100 105', 'https://parkourvalencia.example'),
('b0000000-0000-4000-8000-000000000006', 'Escuela de Escalada Granada','https://picsum.photos/seed/school06/200/200', 'a1b2c3d4-0006-4000-8000-000000000006', 'Rocódromo y salidas a roca en Sierra Nevada.', 'ES', 'Granada',   'info@escaladagranada.example',   '+34 958 100 106', 'https://escaladagranada.example'),
('b0000000-0000-4000-8000-000000000007', 'Surf Camp Ericeira',         'https://picsum.photos/seed/school07/200/200', 'a1b2c3d4-0002-4000-8000-000000000002', 'Campamentos de surf en la reserva mundial de Ericeira.', 'PT', 'Ericeira',  'info@surfcericeira.example',     '+351 261 100 107', 'https://surfcericeira.example'),
('b0000000-0000-4000-8000-000000000008', 'Skate Park Barcelona',       'https://picsum.photos/seed/school08/200/200', 'a1b2c3d4-0001-4000-8000-000000000001', 'Escuela de skate en el Forum con monitores titulados.', 'ES', 'Barcelona', 'info@skateparkbarcelona.example', '+34 930 100 108', 'https://skateparkbarcelona.example'),
('b0000000-0000-4000-8000-000000000009', 'Escuela de Montaña Huesca',  'https://picsum.photos/seed/school09/200/200', 'a1b2c3d4-0006-4000-8000-000000000006', 'Iniciación a la escalada y vías ferratas.', 'ES', 'Huesca',    'info@montanahuesca.example',     '+34 974 100 109', 'https://montanahuesca.example'),
('b0000000-0000-4000-8000-000000000010', 'BMX Porto',                  'https://picsum.photos/seed/school10/200/200', 'a1b2c3d4-0004-4000-8000-000000000004', 'Entrenamiento de BMX race y freestyle.', 'PT', 'Porto',     'info@bmxporto.example',          '+351 220 100 110', 'https://bmxporto.example'),
('b0000000-0000-4000-8000-000000000011', 'Parkour Lisboa',             'https://picsum.photos/seed/school11/200/200', 'a1b2c3d4-0005-4000-8000-000000000005', 'Clases de parkour para adultos y jóvenes.', 'PT', 'Lisboa',    'info@parkourlisboa.example',     '+351 210 100 111', 'https://parkourlisboa.example'),
('b0000000-0000-4000-8000-000000000012', 'Surf Biarritz School',       'https://picsum.photos/seed/school12/200/200', 'a1b2c3d4-0002-4000-8000-000000000002', 'Surf en la costa vasca francesa.', 'FR', 'Biarritz',  'info@surfbiarritz.example',      '+33 559 100 112', 'https://surfbiarritz.example'),
('b0000000-0000-4000-8000-000000000013', 'Snowboard Lyon',             'https://picsum.photos/seed/school13/200/200', 'a1b2c3d4-0003-4000-8000-000000000003', 'Salidas de fin de semana a los Alpes.', 'FR', 'Lyon',      'info@snowboardlyon.example',     '+33 478 100 113', 'https://snowboardlyon.example'),
('b0000000-0000-4000-8000-000000000014', 'Escalada Madrid',            'https://picsum.photos/seed/school14/200/200', 'a1b2c3d4-0006-4000-8000-000000000006', 'Rocódromo urbano con cursos de bloque y cuerda.', 'ES', 'Madrid',    'info@escaladamadrid.example',    '+34 910 100 114', 'https://escaladamadrid.example'),
('b0000000-0000-4000-8000-000000000015', 'Skate Valencia',             'https://picsum.photos/seed/school15/200/200', 'a1b2c3d4-0001-4000-8000-000000000001', 'Clases de skate y campamentos de verano.', 'ES', 'Valencia',  'info@skatevalencia.example',     '+34 960 100 115', 'https://skatevalencia.example');

-- 5. Deportes que practica cada deportista. Las filas con IsActive = 0 son deportes
--    que dejó de practicar: la relación se conserva para no perder maniobras ni puntuaciones.
INSERT INTO `AthleteSports` (`Id`, `AthleteId`, `SportId`, `IsActive`) VALUES
(UUID(), 'a0000000-0000-4000-8000-000000000001', 'a1b2c3d4-0001-4000-8000-000000000001', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000001', 'a1b2c3d4-0005-4000-8000-000000000005', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000002', 'a1b2c3d4-0002-4000-8000-000000000002', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000003', 'a1b2c3d4-0004-4000-8000-000000000004', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000003', 'a1b2c3d4-0001-4000-8000-000000000001', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000004', 'a1b2c3d4-0002-4000-8000-000000000002', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000004', 'a1b2c3d4-0003-4000-8000-000000000003', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000005', 'a1b2c3d4-0005-4000-8000-000000000005', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000005', 'a1b2c3d4-0006-4000-8000-000000000006', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000005', 'a1b2c3d4-0002-4000-8000-000000000002', 0),
(UUID(), 'a0000000-0000-4000-8000-000000000006', 'a1b2c3d4-0006-4000-8000-000000000006', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000007', 'a1b2c3d4-0003-4000-8000-000000000003', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000008', 'a1b2c3d4-0002-4000-8000-000000000002', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000008', 'a1b2c3d4-0001-4000-8000-000000000001', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000009', 'a1b2c3d4-0004-4000-8000-000000000004', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000010', 'a1b2c3d4-0006-4000-8000-000000000006', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000010', 'a1b2c3d4-0005-4000-8000-000000000005', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000011', 'a1b2c3d4-0001-4000-8000-000000000001', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000012', 'a1b2c3d4-0002-4000-8000-000000000002', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000012', 'a1b2c3d4-0003-4000-8000-000000000003', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000012', 'a1b2c3d4-0005-4000-8000-000000000005', 0),
(UUID(), 'a0000000-0000-4000-8000-000000000013', 'a1b2c3d4-0002-4000-8000-000000000002', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000014', 'a1b2c3d4-0006-4000-8000-000000000006', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000015', 'a1b2c3d4-0004-4000-8000-000000000004', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000015', 'a1b2c3d4-0005-4000-8000-000000000005', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000016', 'a1b2c3d4-0002-4000-8000-000000000002', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000017', 'a1b2c3d4-0001-4000-8000-000000000001', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000017', 'a1b2c3d4-0004-4000-8000-000000000004', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000018', 'a1b2c3d4-0003-4000-8000-000000000003', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000019', 'a1b2c3d4-0006-4000-8000-000000000006', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000019', 'a1b2c3d4-0003-4000-8000-000000000003', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000020', 'a1b2c3d4-0005-4000-8000-000000000005', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000021', 'a1b2c3d4-0002-4000-8000-000000000002', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000021', 'a1b2c3d4-0001-4000-8000-000000000001', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000022', 'a1b2c3d4-0002-4000-8000-000000000002', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000023', 'a1b2c3d4-0003-4000-8000-000000000003', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000023', 'a1b2c3d4-0001-4000-8000-000000000001', 0),
(UUID(), 'a0000000-0000-4000-8000-000000000024', 'a1b2c3d4-0006-4000-8000-000000000006', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000025', 'a1b2c3d4-0004-4000-8000-000000000004', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000026', 'a1b2c3d4-0002-4000-8000-000000000002', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000026', 'a1b2c3d4-0003-4000-8000-000000000003', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000027', 'a1b2c3d4-0006-4000-8000-000000000006', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000028', 'a1b2c3d4-0003-4000-8000-000000000003', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000029', 'a1b2c3d4-0001-4000-8000-000000000001', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000030', 'a1b2c3d4-0005-4000-8000-000000000005', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000030', 'a1b2c3d4-0006-4000-8000-000000000006', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000031', 'a1b2c3d4-0001-4000-8000-000000000001', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000031', 'a1b2c3d4-0005-4000-8000-000000000005', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000032', 'a1b2c3d4-0004-4000-8000-000000000004', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000033', 'a1b2c3d4-0002-4000-8000-000000000002', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000034', 'a1b2c3d4-0006-4000-8000-000000000006', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000035', 'a1b2c3d4-0002-4000-8000-000000000002', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000035', 'a1b2c3d4-0001-4000-8000-000000000001', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000036', 'a1b2c3d4-0004-4000-8000-000000000004', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000036', 'a1b2c3d4-0001-4000-8000-000000000001', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000037', 'a1b2c3d4-0005-4000-8000-000000000005', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000037', 'a1b2c3d4-0004-4000-8000-000000000004', 0),
(UUID(), 'a0000000-0000-4000-8000-000000000038', 'a1b2c3d4-0006-4000-8000-000000000006', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000038', 'a1b2c3d4-0003-4000-8000-000000000003', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000039', 'a1b2c3d4-0003-4000-8000-000000000003', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000040', 'a1b2c3d4-0003-4000-8000-000000000003', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000040', 'a1b2c3d4-0006-4000-8000-000000000006', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000041', 'a1b2c3d4-0002-4000-8000-000000000002', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000042', 'a1b2c3d4-0005-4000-8000-000000000005', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000042', 'a1b2c3d4-0006-4000-8000-000000000006', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000043', 'a1b2c3d4-0004-4000-8000-000000000004', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000044', 'a1b2c3d4-0002-4000-8000-000000000002', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000044', 'a1b2c3d4-0006-4000-8000-000000000006', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000044', 'a1b2c3d4-0003-4000-8000-000000000003', 0),
(UUID(), 'a0000000-0000-4000-8000-000000000045', 'a1b2c3d4-0006-4000-8000-000000000006', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000046', 'a1b2c3d4-0001-4000-8000-000000000001', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000046', 'a1b2c3d4-0003-4000-8000-000000000003', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000047', 'a1b2c3d4-0005-4000-8000-000000000005', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000048', 'a1b2c3d4-0002-4000-8000-000000000002', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000049', 'a1b2c3d4-0004-4000-8000-000000000004', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000049', 'a1b2c3d4-0005-4000-8000-000000000005', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000050', 'a1b2c3d4-0002-4000-8000-000000000002', 1),
(UUID(), 'a0000000-0000-4000-8000-000000000050', 'a1b2c3d4-0001-4000-8000-000000000001', 1);

-- 6. Servicios de cada escuela (dos por escuela).
INSERT INTO `SchoolServices` (`Id`, `SchoolId`, `Name`, `Description`, `Price`, `Currency`) VALUES
(UUID(), 'b0000000-0000-4000-8000-000000000001', 'Clases de iniciación',      'Grupo reducido con material incluido.',            35.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000001', 'Sesión libre de skatepark', 'Acceso por horas a la rampa cubierta.',            20.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000002', 'Curso de fin de semana',    'Dos días de surf con tabla y neopreno.',          120.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000002', 'Alquiler de tabla',         'Tabla y neopreno por una mañana.',                 25.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000003', 'Temporada de nieve',        'Bono de temporada con clases semanales.',         450.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000003', 'Clase particular',          'Una hora con monitor dedicado.',                   60.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000004', 'Entrenamiento de trucos',   'Sesión técnica en la pista.',                      30.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000004', 'Ruta de descenso',          'Salida guiada por el circuito.',                   40.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000005', 'Taller urbano',             'Introducción al parkour en el cauce.',             25.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000005', 'Entrenamiento grupal',      'Sesión semanal de acondicionamiento.',             15.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000006', 'Curso de rocódromo',        'Cuatro sesiones de iniciación a la cuerda.',       40.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000006', 'Salida a roca',             'Jornada guiada con material incluido.',            70.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000007', 'Campamento de surf',        'Semana completa con alojamiento y comidas.',      520.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000007', 'Clase suelta',              'Sesión de dos horas con monitor.',                 45.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000008', 'Curso de skate',            'Ocho sesiones repartidas en un mes.',             160.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000008', 'Cumpleaños en el park',     'Dos horas de actividad para un grupo.',           180.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000009', 'Iniciación a la escalada',  'Material y seguro incluidos.',                     55.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000009', 'Vía ferrata',               'Salida guiada de medio día.',                      65.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000010', 'Entrenamiento de pista',    'Sesiones técnicas en grupo.',                      30.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000010', 'Freestyle',                 'Módulo de trucos y saltos.',                       35.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000011', 'Clase de parkour',          'Sesión de dos horas para adultos.',                20.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000011', 'Taller de fin de semana',   'Intensivo de dos días.',                           50.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000012', 'Curso de surf',             'Cinco sesiones en la playa.',                     150.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000012', 'Alquiler de material',      'Tabla y neopreno por un día.',                     30.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000013', 'Fin de semana en los Alpes','Transporte y forfait incluidos.',                 260.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000013', 'Clase de freestyle',        'Sesión en el snowpark.',                           70.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000014', 'Curso de bloque',           'Cuatro sesiones de técnica.',                      45.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000014', 'Curso de cuerda',           'Iniciación al aseguramiento.',                     55.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000015', 'Campamento de verano',      'Dos semanas de skate para jóvenes.',              300.00, 'EUR'),
(UUID(), 'b0000000-0000-4000-8000-000000000015', 'Clase suelta',              'Sesión de una hora con monitor.',                  22.00, 'EUR');

-- 7. Maniobras declaradas: las tres primeras por orden alfabético de cada deporte que el
--    deportista practica hoy. Los deportes inactivos no tienen maniobras declaradas.
INSERT INTO `AthleteSkills` (`Id`, `AthleteSportId`, `SkillId`, `IsEnabled`, `DeclaredAt`)
SELECT UUID(), relation.`Id`, skill.`Id`, 1, '2026-05-10 10:00:00'
FROM `AthleteSports` AS relation
JOIN (
    SELECT `Id`, `SportId`,
           ROW_NUMBER() OVER (PARTITION BY `SportId` ORDER BY `Name`) AS `Position`
    FROM `Skills`
    WHERE `IsActive` = 1
) AS skill
  ON skill.`SportId` = relation.`SportId` AND skill.`Position` <= 3
WHERE relation.`IsActive` = 1;

-- 8. Amistades entre deportistas (par canónico: el identificador menor primero).
INSERT INTO `Friendships` (`Id`, `UserAId`, `UserBId`, `StartedAt`) VALUES
('f0000000-0000-4000-8000-000000000001', 'a0000000-0000-4000-8000-000000000001', 'a0000000-0000-4000-8000-000000000002', '2026-04-12 18:30:00'),
('f0000000-0000-4000-8000-000000000002', 'a0000000-0000-4000-8000-000000000001', 'a0000000-0000-4000-8000-000000000003', '2026-04-14 20:10:00'),
('f0000000-0000-4000-8000-000000000003', 'a0000000-0000-4000-8000-000000000002', 'a0000000-0000-4000-8000-000000000004', '2026-04-18 09:45:00'),
('f0000000-0000-4000-8000-000000000004', 'a0000000-0000-4000-8000-000000000003', 'a0000000-0000-4000-8000-000000000005', '2026-04-21 17:05:00'),
('f0000000-0000-4000-8000-000000000005', 'a0000000-0000-4000-8000-000000000004', 'a0000000-0000-4000-8000-000000000006', '2026-04-25 12:20:00'),
('f0000000-0000-4000-8000-000000000006', 'a0000000-0000-4000-8000-000000000005', 'a0000000-0000-4000-8000-000000000007', '2026-05-02 19:00:00'),
('f0000000-0000-4000-8000-000000000007', 'a0000000-0000-4000-8000-000000000006', 'a0000000-0000-4000-8000-000000000008', '2026-05-06 08:40:00'),
('f0000000-0000-4000-8000-000000000008', 'a0000000-0000-4000-8000-000000000007', 'a0000000-0000-4000-8000-000000000009', '2026-05-11 16:15:00'),
('f0000000-0000-4000-8000-000000000009', 'a0000000-0000-4000-8000-000000000008', 'a0000000-0000-4000-8000-000000000010', '2026-05-15 11:35:00'),
('f0000000-0000-4000-8000-000000000010', 'a0000000-0000-4000-8000-000000000009', 'a0000000-0000-4000-8000-000000000011', '2026-05-19 21:25:00'),
('f0000000-0000-4000-8000-000000000011', 'a0000000-0000-4000-8000-000000000010', 'a0000000-0000-4000-8000-000000000012', '2026-05-23 10:05:00'),
('f0000000-0000-4000-8000-000000000012', 'a0000000-0000-4000-8000-000000000013', 'a0000000-0000-4000-8000-000000000014', '2026-05-28 18:50:00');

-- 9. Asistencias a escuela. Las aceptadas habilitan a la escuela para puntuar al deportista;
--     una queda pendiente y otra rechazada, que no habilitan nada.
INSERT INTO `SchoolAttendances` (`Id`, `AthleteId`, `SchoolId`, `InitiatedById`, `Status`, `RequestedAt`, `ResolvedAt`) VALUES
('ab000000-0000-4000-8000-000000000001', 'a0000000-0000-4000-8000-000000000001', 'b0000000-0000-4000-8000-000000000001', 'a0000000-0000-4000-8000-000000000001', 1, '2026-06-01 09:00:00', '2026-06-02 10:30:00'),
('ab000000-0000-4000-8000-000000000002', 'a0000000-0000-4000-8000-000000000002', 'b0000000-0000-4000-8000-000000000002', 'a0000000-0000-4000-8000-000000000002', 1, '2026-06-01 09:10:00', '2026-06-02 10:35:00'),
('ab000000-0000-4000-8000-000000000003', 'a0000000-0000-4000-8000-000000000003', 'b0000000-0000-4000-8000-000000000004', 'a0000000-0000-4000-8000-000000000003', 1, '2026-06-03 11:00:00', '2026-06-04 09:15:00'),
('ab000000-0000-4000-8000-000000000004', 'a0000000-0000-4000-8000-000000000004', 'b0000000-0000-4000-8000-000000000002', 'a0000000-0000-4000-8000-000000000004', 1, '2026-06-03 11:20:00', '2026-06-04 09:25:00'),
('ab000000-0000-4000-8000-000000000005', 'a0000000-0000-4000-8000-000000000005', 'b0000000-0000-4000-8000-000000000005', 'a0000000-0000-4000-8000-000000000005', 1, '2026-06-05 16:00:00', '2026-06-06 12:00:00'),
('ab000000-0000-4000-8000-000000000006', 'a0000000-0000-4000-8000-000000000006', 'b0000000-0000-4000-8000-000000000006', 'a0000000-0000-4000-8000-000000000006', 1, '2026-06-05 16:30:00', '2026-06-06 12:10:00'),
('ab000000-0000-4000-8000-000000000007', 'a0000000-0000-4000-8000-000000000007', 'b0000000-0000-4000-8000-000000000003', 'a0000000-0000-4000-8000-000000000007', 1, '2026-06-08 08:45:00', '2026-06-08 17:40:00'),
('ab000000-0000-4000-8000-000000000008', 'a0000000-0000-4000-8000-000000000008', 'b0000000-0000-4000-8000-000000000007', 'a0000000-0000-4000-8000-000000000008', 1, '2026-06-09 09:05:00', '2026-06-10 10:00:00'),
('ab000000-0000-4000-8000-000000000009', 'a0000000-0000-4000-8000-000000000009', 'b0000000-0000-4000-8000-000000000004', 'a0000000-0000-4000-8000-000000000009', 1, '2026-06-09 09:25:00', '2026-06-10 10:05:00'),
('ab000000-0000-4000-8000-000000000010', 'a0000000-0000-4000-8000-000000000010', 'b0000000-0000-4000-8000-000000000014', 'a0000000-0000-4000-8000-000000000010', 1, '2026-06-11 14:30:00', '2026-06-12 08:50:00'),
('ab000000-0000-4000-8000-000000000011', 'a0000000-0000-4000-8000-000000000011', 'b0000000-0000-4000-8000-000000000008', 'a0000000-0000-4000-8000-000000000011', 1, '2026-06-12 15:10:00', '2026-06-13 09:20:00'),
('ab000000-0000-4000-8000-000000000012', 'a0000000-0000-4000-8000-000000000012', 'b0000000-0000-4000-8000-000000000012', 'a0000000-0000-4000-8000-000000000012', 1, '2026-06-14 10:00:00', '2026-06-15 11:00:00'),
('ab000000-0000-4000-8000-000000000013', 'a0000000-0000-4000-8000-000000000013', 'b0000000-0000-4000-8000-000000000002', 'a0000000-0000-4000-8000-000000000013', 1, '2026-06-16 09:40:00', '2026-06-17 10:15:00'),
('ab000000-0000-4000-8000-000000000014', 'a0000000-0000-4000-8000-000000000014', 'b0000000-0000-4000-8000-000000000006', 'a0000000-0000-4000-8000-000000000014', 1, '2026-06-18 11:25:00', '2026-06-19 12:30:00'),
('ab000000-0000-4000-8000-000000000015', 'a0000000-0000-4000-8000-000000000015', 'b0000000-0000-4000-8000-000000000010', 'a0000000-0000-4000-8000-000000000015', 1, '2026-06-20 13:00:00', '2026-06-21 14:10:00'),
('ab000000-0000-4000-8000-000000000016', 'a0000000-0000-4000-8000-000000000016', 'b0000000-0000-4000-8000-000000000002', 'a0000000-0000-4000-8000-000000000016', 0, '2026-06-22 09:30:00', NULL),
('ab000000-0000-4000-8000-000000000017', 'a0000000-0000-4000-8000-000000000017', 'b0000000-0000-4000-8000-000000000015', 'a0000000-0000-4000-8000-000000000017', 2, '2026-06-23 10:45:00', '2026-06-24 08:30:00');

-- 10. Puntuaciones. Se generan desde las relaciones que las legitiman, como exige el dominio:
--     una escuela solo puntúa a deportistas con asistencia aceptada, y un deportista solo a sus
--     amigos. El valor se deriva del par (maniobra, autor) para que sea reproducible (3-5 y 2-5).
INSERT INTO `Ratings` (`Id`, `AthleteSkillId`, `AuthorId`, `Value`, `CreatedAt`, `UpdatedAt`)
SELECT UUID(), athleteSkill.`Id`, attendance.`SchoolId`,
       3 + (CRC32(CONCAT(athleteSkill.`Id`, attendance.`SchoolId`)) % 3),
       '2026-09-20 12:00:00', NULL
FROM `AthleteSkills` AS athleteSkill
JOIN `AthleteSports` AS relation ON relation.`Id` = athleteSkill.`AthleteSportId`
JOIN `SchoolAttendances` AS attendance
  ON attendance.`AthleteId` = relation.`AthleteId` AND attendance.`Status` = 1;

INSERT INTO `Ratings` (`Id`, `AthleteSkillId`, `AuthorId`, `Value`, `CreatedAt`, `UpdatedAt`)
SELECT UUID(), athleteSkill.`Id`, friendship.`UserBId`,
       2 + (CRC32(CONCAT(athleteSkill.`Id`, friendship.`UserBId`)) % 4),
       '2026-10-02 19:15:00', NULL
FROM `AthleteSkills` AS athleteSkill
JOIN `AthleteSports` AS relation ON relation.`Id` = athleteSkill.`AthleteSportId`
JOIN `Friendships` AS friendship ON friendship.`UserAId` = relation.`AthleteId`;

COMMIT;

-- Limpieza, si hace falta deshacer. Amistades, asistencias y puntuaciones no caen en cascada,
-- así que van primero; después las cuentas arrastran perfiles, deportes y servicios.
-- DELETE FROM `Ratings`
--  WHERE `AuthorId` IN (SELECT `Id` FROM `Users`
--                       WHERE `ExternalIdentityId` LIKE 'keycloak-athlete-%'
--                          OR `ExternalIdentityId` LIKE 'keycloak-school-%');
-- DELETE FROM `Friendships`
--  WHERE `UserAId` IN (SELECT `Id` FROM `Users` WHERE `ExternalIdentityId` LIKE 'keycloak-athlete-%');
-- DELETE FROM `SchoolAttendances`
--  WHERE `AthleteId` IN (SELECT `Id` FROM `Users` WHERE `ExternalIdentityId` LIKE 'keycloak-athlete-%');
-- DELETE FROM `Users`
--  WHERE `ExternalIdentityId` LIKE 'keycloak-athlete-%'
--     OR `ExternalIdentityId` LIKE 'keycloak-school-%';
