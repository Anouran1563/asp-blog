**AspBlog**  
Blog Web application built with ASP.NET Core 10 Razor Pages and SQL Server.  
**Introduction**  
AspBlog lets you create tags, write posts and read them as cards.  
/AddTagPage — Create a new tag.  
/CreatePostPage — Write and publish a post.  
/ViewPost — List all posts alongside their tags.  
   
   
**Dependencies**  
- [.Net 10.0-SDK](https://dotnet.microsoft.com/download "https://dotnet.microsoft.com/download") \& reachable SQL Server instance  
- NuGet packages (restored automatically):  
  - `Microsoft.EntityFrameworkCore` 10.0.0  
  - `Microsoft.EntityFrameworkCore.SqlServer` 10.0.0  
  - `Microsoft.EntityFrameworkCore.Design` 10.0.0  
   
**Setup**  
1. Clone the repository and navigate to the project folder.  
2. Configure User Secrets so your database credentials stay out of source control.  
3. Run the app—Entity Framework will create and migrate the database automatically on startup.  
**bash**  
git clone \<repo-url>  
cd asp-blog  
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=AspBlog;User Id=\<user>;Password=\<password>;TrustServerCertificate=True"  
dotnet run  
   
**Important to know**  
- There is no authentication yet. Anyone who can reach the app can create tags and posts and see hidden posts, so run it only locally or on a trusted network.  
- Navigation buttons currently generate MVC-style query URLs (/?action=Create&controller= & /?action=Add&controller=) navigate directly to /CreatePostPage and /AddTagPage instead.  
   
   
**Planned**  
- Update and deleting posts  
- Add admin and guest authentication (showing only visible posts to guests)  
- Add dedicated URL slugs for individual posts  
