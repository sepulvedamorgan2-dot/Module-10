﻿using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NLog;
// Create and save a new Blog
string? choice = "";
var name = "";
var blog = new Blog { };
var db = new DataContext();
while (true)
{
    Console.WriteLine("Options:\n\t1. Display all blogs\n\t2. Add blog\n\t3. Create Post\n\t4. Display Posts\n[Enter] to end");
    Console.Write("Choice:");
    choice = Console.ReadLine();
    var query = db.Blogs.OrderBy(b => b.Name).Include(b => b.Posts);
    var querypost = db.Posts.OrderBy(b => b.PostId);
    if (choice == "1")
    {
        Console.Write("All blogs in the database:");
        foreach (var item in query)
        {
            Console.WriteLine(item.Name);
        }
        Console.Write("[Enter] to continue:");
        Console.ReadLine();
    }
    else if (choice == "2")
    {
        Console.Write("\tEnter a name for a new Blog: ");
        name = Console.ReadLine();
        blog = new Blog { Name = name };
        db = new DataContext();
        db.AddBlog(blog);
    }
    else if (choice == "3")
    {
        // Prompt the user to select the Blog they are posting to
        Console.Write("All blogs in the database:");
        foreach (var item in query)
        {
            Console.WriteLine(item.Name);
        }
        while (true)
        {
            Console.Write("Enter name blog to post to: ");
            choice = Console.ReadLine();
            if (query.Where(c => c.Name.Contains(choice)).Count() > 0)
            {

                break;
            }
        }
        int blogidd = 0;
        foreach (var ugh in query.Where(c => c.Name.Contains(choice)))
        {
            blogidd = ugh.BlogId;

        }
        Blog blogblog = query.FirstOrDefault(c => c.BlogId.Equals(blogidd));
        Console.WriteLine("Enter Post title:");
        string title = Console.ReadLine();
        Console.WriteLine("Enter Post content:");
        string content = Console.ReadLine();
        Post posttoadd = new Post();
        posttoadd.Title = title;
        posttoadd.Content = content;
        posttoadd.BlogId = blogidd;
        db = new DataContext();
        db.AddPost(posttoadd);
        // Once the Blog is selected, the Post details can be entered
        // Posts should be saved to the Posts table
        // All user errors must be handled
    }
    else if (choice == "4")
    {
        Console.WriteLine("All Posts in the database:");
        foreach (var item in query)
        {
            Console.WriteLine(item.Name);
        }
        while (true)
        {
            Console.Write("Enter name of blog to view their posts: ");
            choice = Console.ReadLine();
            if (query.Where(c => c.Name.Contains(choice)).Count() > 0)
            {
                break;
            }
        }
            int blogidd = 0;
            foreach (var ugh in query.Where(c => c.Name.Equals(choice)))
            {
                blogidd = ugh.BlogId;
            }
            Console.WriteLine(blogidd);
            foreach (var blogg in querypost.Where(c => c.BlogId.Equals(blogidd)))
            {
                Console.WriteLine($"{blogg.Title}: {blogg.Content}");
            }
    }
    else
    {
        break;
    }


        Console.Write("[Enter] to continue:");
        Console.ReadLine();
        
    }






        // Display all Blogs from the database

    
