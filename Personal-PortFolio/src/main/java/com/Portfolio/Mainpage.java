package com.Portfolio;

import jakarta.servlet.RequestDispatcher;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.sql.Connection;
import java.sql.PreparedStatement;

import com.db.DatabaseConfig;

/**
 * Servlet implementation class Mainpage
 */
@WebServlet("/Mainpage")
public class Mainpage extends HttpServlet {
	
	protected void doPost(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		DatabaseConfig d= new DatabaseConfig();
		
		Connection c=d.getConnection();	 

		 
		String name=request.getParameter("name");
		String email=request.getParameter("email");
		String subject=request.getParameter("subject");
		String address=request.getParameter("address");
	    //insert query 
		String sql="INSERT INTO your_table_name (name, email, subject, address) VALUES (?, ?, ?, ?)";
		try( PreparedStatement ps = c.prepareStatement(sql)) {

             ps.setString(1, name);
             ps.setString(2, email);
             ps.setString(3, subject);
             ps.setString(4, address);

             int rowsInserted = ps.executeUpdate();
		
             if(rowsInserted>0)
             {
		
		RequestDispatcher rd= request.getRequestDispatcher("Dashboard.html");
		rd.forward(request, response);
             }
	}

	}


