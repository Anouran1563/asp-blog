### AspBlog 
Blog Web application built on ASP.NET Core 10 Razor Pages and SQL Server.  
**Introduction**  
 AspBlog lets you create tags, write posts and read them as cards. /Index ![App Screenshot](Screenshots/1Start.png)  
     
/AddTagPage — Create a new tag.   
![App Screenshot](Screenshots/AddTag.png)
 

/CreatePostPage — Write and publish a post.![App Screenshot](Screenshots/CreatePost.png)  
    
/ViewPost — List all posts alongside their tags.  
![App Screenshot](Screenshots/Posts.png) 
 

**Dependencies**  
- [.Net 10.0-SDK & reachable SQL Server instance](https://dotnet.microsoft.com/download "https://dotnet.microsoft.com/download")  
- NuGet packages (restored automatically):  
  - `Microsoft.EntityFrameworkCore` 10.0.16  
  - `Microsoft.EntityFrameworkCore.SqlServer` 10.0.16  
  - `Microsoft.EntityFrameworkCore.Design` 10.0.16  
   
 
  
**Setup**
1. Clone the repository and navigate to the project folder.  
2. Configure User Secrets so your database credentials stay out of source control.  
3. Run the app—Entity Framework will create and migrate the database automatically on startup.  


```bash  
  git clone https://github.com/Anouran1563/asp-blog  
  cd asp-blog  
  dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=AspBlog;User Id=\<user>;Password=\<password>;TrustServerCertificate=True"  
  dotnet run  
```
**Important to know**\
• Replace `<user>` and `<password>` with your credentials.\
• There is no authorization yet. Anyone who can reach the app on localhost can create tags and posts and see hidden posts, so run it only locally or on a trusted network.\
• Created posts cannot be edited or deleted, so double-check details before submitting. ![App Screenshot](Screenshots/Privacy.png)
• Authentication is now successfully applied in branch authentication, but logout before leaving as the browser doesn't automatically clear cookies.\
 \
**Planned**\
• Update and deleting posts\
• Add admin and guest authorization (showing only visible posts to guests)\
• Filter Posts by Author or Tags.\
• Tags management

