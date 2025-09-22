CREATE PROCEDURE [dbo].[sp_User_GetALL]
AS
Begin
	select Id ,firstname , lastname
	from dbo.[User] ; 
end
