package com.db;
import java.sql.*;

public class DatabaseConfig {
Connection con;
PreparedStatement ps;
public DatabaseConfig()
{
	try
	{ Class.forName("com.mysql.cj.jdbc.Driver");
		con=DriverManager.getConnection("jdbc:mysql://localhost:3306/company","root","saqib5a");
	}
	catch(Exception r) {}
}
	public Connection getConnection()
	{	return con;
	}
}





 