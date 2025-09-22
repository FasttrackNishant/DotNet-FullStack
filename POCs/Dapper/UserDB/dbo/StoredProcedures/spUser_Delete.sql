CREATE PROCEDURE [dbo].[spUser_Delete]
	@Id int
AS
begin
	delete from dbo.[user]
	where Id = @Id;
end;