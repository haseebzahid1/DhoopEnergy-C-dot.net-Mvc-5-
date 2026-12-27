/* Messages from the Contact page of the Dhoop Energy website.
   Safe to run again: it only adds what is missing. */

if object_id('dbo.Contact') is null
create table Contact
(
    ContactId int identity
        primary key,
    -- The number the customer sees, for example CN00001. SQL Server fills it in.
    RequestNo as ('CN' + case when ContactId < 100000
                              then right('0000' + convert(varchar(10), ContactId), 5)
                              else convert(varchar(10), ContactId) end) persisted,
    Name      nvarchar(100)  not null,
    Email     nvarchar(100)  not null,
    Phone     nvarchar(20),
    Suburb    nvarchar(100),
    Message   nvarchar(2000) not null,
    -- 0 Unread, 1 Read, 2 Rejected, 3 In Process
    StatusId  int      default 0         not null,
    CreatedOn datetime default getdate() not null,
    UpdatedOn datetime,
    UpdatedBy nvarchar(100),
    -- 0 hides it
    Active    bit constraint DF_Contact_Active default 1 not null
)

-- Tables made before Active was added
if col_length('dbo.Contact', 'Active') is null
    alter table dbo.Contact add Active bit not null constraint DF_Contact_Active default 1
