CREATE PROCEDURE [dbo].[sp_GetUser]
	@Id int
AS
begin
	select Id ,firstname , lastname
	from dbo.[user]
	where Id = @Id;
end


