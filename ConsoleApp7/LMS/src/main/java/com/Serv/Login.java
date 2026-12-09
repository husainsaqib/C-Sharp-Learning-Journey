package com.Serv;

import jakarta.servlet.RequestDispatcher;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import java.io.IOException;

/**
 * Servlet implementation class Login
 */
@WebServlet("/Login")
public class Login extends HttpServlet {
		protected void doPost(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		    
			String user=request.getParameter("user");
			String pass=request.getParameter("pass");
			
			if(user.equals("admin") && pass.equals("admin123"))
			{
			RequestDispatcher rd =request.getRequestDispatcher("dashboard.html");
			rd.forward(request, response);
			}
			else
			{
				response.sendRedirect("loginform.html");
			}
			
			
	}

}
