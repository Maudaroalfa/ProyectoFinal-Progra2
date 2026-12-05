-- Proyecto final Programacion II

create database ProyectoFinalUH
GO

use ProyectoFinalUH
GO

-- tabla Usuarios
create table Usuarios
(
   UsuarioID int primary key,
   Nombre varchar(100) not null,
   CorreoElectronico varchar(100) not null unique,
   Telefono varchar(20),
   Clave varchar(50) not null
)
GO

-- tabla Equipos
create table Equipos
(
   EquipoID int primary key,
   TipoEquipo varchar(50) not null,
   Modelo varchar(50),
   UsuarioID int not null,
   foreign key (UsuarioID) references Usuarios(UsuarioID)
)
GO

-- tabla Reparaciones
create table Reparaciones
(
   ReparacionID int primary key,
   EquipoID int not null,
   FechaSolicitud date not null,
   Estado varchar(30) not null,
   foreign key (EquipoID) references Equipos(EquipoID)
)
GO

-- tabla DetallesReparacion
create table DetallesReparacion
(
   DetalleID int primary key,
   ReparacionID int not null,
   Descripcion varchar(200) not null,
   FechaInicio date not null,
   FechaFin date,
   foreign key (ReparacionID) references Reparaciones(ReparacionID)
)
GO

-- tabla Tecnicos
create table Tecnicos
(
   TecnicoID int primary key,
   Nombre varchar(100) not null,
   Especialidad varchar(50)
)
GO

-- tabla Asignaciones
create table Asignaciones
(
   AsignacionID int primary key,
   ReparacionID int not null,
   TecnicoID int not null,
   FechaAsignacion date not null,
   foreign key (ReparacionID) references Reparaciones(ReparacionID),
   foreign key (TecnicoID) references Tecnicos(TecnicoID)
)
GO

-- Datos de prueba
insert into Usuarios (UsuarioID, Nombre, CorreoElectronico, Telefono, Clave) values
    (1, 'Maria Lopez', 'maria@uh.com', '8888-1111', '123'),
    (2, 'Jose Ramirez', 'jose@uh.com', '8888-2222', '456'),
    (3, 'Karla Perez', 'karla@uh.com', '8888-3333', '789')

insert into Tecnicos (TecnicoID, Nombre, Especialidad) values
    (1, 'Carlos Mora', 'Computadoras'),
    (2, 'Ana Vargas', 'Impresoras'),
    (3, 'Luis Solano', 'Redes')

insert into Equipos (EquipoID, TipoEquipo, Modelo, UsuarioID) values
    (1, 'Laptop', 'Dell Inspiron 15', 1),
    (2, 'Impresora', 'HP LaserJet 1020', 2),
    (3, 'Celular', 'Samsung A54', 1)

insert into Reparaciones (ReparacionID, EquipoID, FechaSolicitud, Estado) values
    (1, 1, '2026-11-20', 'En proceso'),
    (2, 2, '2026-11-25', 'Pendiente')

insert into DetallesReparacion (DetalleID, ReparacionID, Descripcion, FechaInicio, FechaFin) values
    (1, 1, 'Cambio de pantalla', '2026-11-21', '2026-11-23'),
    (2, 1, 'Limpieza interna', '2026-11-23', null)

insert into Asignaciones (AsignacionID, ReparacionID, TecnicoID, FechaAsignacion) values
    (1, 1, 1, '2026-11-21'),
    (2, 2, 2, '2026-11-26')
GO

-- Usuarios

create procedure sp_AgregarUsuario
    @UsuarioID int,
    @Nombre varchar(100),
    @CorreoElectronico varchar(100),
    @Telefono varchar(20),
    @Clave varchar(50)
as
begin
    insert into Usuarios (UsuarioID, Nombre, CorreoElectronico, Telefono, Clave)
    values (@UsuarioID, @Nombre, @CorreoElectronico, @Telefono, @Clave)
end
GO

create procedure sp_ActualizarUsuario
    @UsuarioID int,
    @Nombre varchar(100),
    @CorreoElectronico varchar(100),
    @Telefono varchar(20),
    @Clave varchar(50)
as
begin
    update Usuarios
    set Nombre = @Nombre,
        CorreoElectronico = @CorreoElectronico,
        Telefono = @Telefono,
        Clave = @Clave
    where UsuarioID = @UsuarioID
end
GO

create procedure sp_EliminarUsuario
    @UsuarioID int
as
begin
    delete from Usuarios where UsuarioID = @UsuarioID
end
GO

create procedure sp_ConsultarUsuarios
as
begin
    select UsuarioID as [ID], Nombre, CorreoElectronico as [Correo electrónico], Telefono as [Teléfono]
    from Usuarios
    order by UsuarioID
end
GO

-- Equipos

create procedure sp_AgregarEquipo
    @EquipoID int,
    @TipoEquipo varchar(50),
    @Modelo varchar(50),
    @UsuarioID int
as
begin
    insert into Equipos (EquipoID, TipoEquipo, Modelo, UsuarioID)
    values (@EquipoID, @TipoEquipo, @Modelo, @UsuarioID)
end
GO

create procedure sp_ActualizarEquipo
    @EquipoID int,
    @TipoEquipo varchar(50),
    @Modelo varchar(50),
    @UsuarioID int
as
begin
    update Equipos
    set TipoEquipo = @TipoEquipo,
        Modelo = @Modelo,
        UsuarioID = @UsuarioID
    where EquipoID = @EquipoID
end
GO

create procedure sp_EliminarEquipo
    @EquipoID int
as
begin
    delete from Equipos where EquipoID = @EquipoID
end
GO

create procedure sp_ConsultarEquipos
as
begin
    select EquipoID as [ID], TipoEquipo as [Tipo de equipo], Modelo, UsuarioID as [ID del usuario]
    from Equipos
    order by EquipoID
end
GO

-- Reparaciones

create procedure sp_AgregarReparacion
    @ReparacionID int,
    @EquipoID int,
    @FechaSolicitud date,
    @Estado varchar(30)
as
begin
    insert into Reparaciones (ReparacionID, EquipoID, FechaSolicitud, Estado)
    values (@ReparacionID, @EquipoID, @FechaSolicitud, @Estado)
end
GO

create procedure sp_ActualizarReparacion
    @ReparacionID int,
    @EquipoID int,
    @FechaSolicitud date,
    @Estado varchar(30)
as
begin
    update Reparaciones
    set EquipoID = @EquipoID,
        FechaSolicitud = @FechaSolicitud,
        Estado = @Estado
    where ReparacionID = @ReparacionID
end
GO

create procedure sp_EliminarReparacion
    @ReparacionID int
as
begin
    delete from Reparaciones where ReparacionID = @ReparacionID
end
GO

create procedure sp_ConsultarReparaciones
as
begin
    select ReparacionID as [ID], EquipoID as [ID del equipo], convert(varchar(10), FechaSolicitud, 23) as [Fecha de solicitud], Estado
    from Reparaciones
    order by ReparacionID
end
GO

-- DetallesReparacion

create procedure sp_AgregarDetalleReparacion
    @DetalleID int,
    @ReparacionID int,
    @Descripcion varchar(200),
    @FechaInicio date,
    @FechaFin date
as
begin
    insert into DetallesReparacion (DetalleID, ReparacionID, Descripcion, FechaInicio, FechaFin)
    values (@DetalleID, @ReparacionID, @Descripcion, @FechaInicio, @FechaFin)
end
GO

create procedure sp_ActualizarDetalleReparacion
    @DetalleID int,
    @ReparacionID int,
    @Descripcion varchar(200),
    @FechaInicio date,
    @FechaFin date
as
begin
    update DetallesReparacion
    set ReparacionID = @ReparacionID,
        Descripcion = @Descripcion,
        FechaInicio = @FechaInicio,
        FechaFin = @FechaFin
    where DetalleID = @DetalleID
end
GO

create procedure sp_EliminarDetalleReparacion
    @DetalleID int
as
begin
    delete from DetallesReparacion where DetalleID = @DetalleID
end
GO

create procedure sp_ConsultarDetallesReparacion
as
begin
    select DetalleID as [ID], ReparacionID as [ID de la reparación], Descripcion as [Descripción], convert(varchar(10), FechaInicio, 23) as [Fecha de inicio], convert(varchar(10), FechaFin, 23) as [Fecha de fin]
    from DetallesReparacion
    order by DetalleID
end
GO

-- Tecnicos

create procedure sp_AgregarTecnico
    @TecnicoID int,
    @Nombre varchar(100),
    @Especialidad varchar(50)
as
begin
    insert into Tecnicos (TecnicoID, Nombre, Especialidad)
    values (@TecnicoID, @Nombre, @Especialidad)
end
GO

create procedure sp_ActualizarTecnico
    @TecnicoID int,
    @Nombre varchar(100),
    @Especialidad varchar(50)
as
begin
    update Tecnicos
    set Nombre = @Nombre,
        Especialidad = @Especialidad
    where TecnicoID = @TecnicoID
end
GO

create procedure sp_EliminarTecnico
    @TecnicoID int
as
begin
    delete from Tecnicos where TecnicoID = @TecnicoID
end
GO

create procedure sp_ConsultarTecnicos
as
begin
    select TecnicoID as [ID], Nombre, Especialidad
    from Tecnicos
    order by TecnicoID
end
GO

-- Asignaciones

create procedure sp_AgregarAsignacion
    @AsignacionID int,
    @ReparacionID int,
    @TecnicoID int,
    @FechaAsignacion date
as
begin
    insert into Asignaciones (AsignacionID, ReparacionID, TecnicoID, FechaAsignacion)
    values (@AsignacionID, @ReparacionID, @TecnicoID, @FechaAsignacion)
end
GO

create procedure sp_ActualizarAsignacion
    @AsignacionID int,
    @ReparacionID int,
    @TecnicoID int,
    @FechaAsignacion date
as
begin
    update Asignaciones
    set ReparacionID = @ReparacionID,
        TecnicoID = @TecnicoID,
        FechaAsignacion = @FechaAsignacion
    where AsignacionID = @AsignacionID
end
GO

create procedure sp_EliminarAsignacion
    @AsignacionID int
as
begin
    delete from Asignaciones where AsignacionID = @AsignacionID
end
GO

create procedure sp_ConsultarAsignaciones
as
begin
    select AsignacionID as [ID], ReparacionID as [ID de la reparación], TecnicoID as [ID del técnico], convert(varchar(10), FechaAsignacion, 23) as [Fecha de asignación]
    from Asignaciones
    order by AsignacionID
end
GO

-- Login
create procedure sp_ValidarUsuario
    @CorreoElectronico varchar(100),
    @Clave varchar(50)
as
begin
    select Nombre, CorreoElectronico
    from Usuarios
    where CorreoElectronico = @CorreoElectronico and Clave = @Clave
end
GO

select name from sys.procedures order by name
