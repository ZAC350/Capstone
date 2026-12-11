<% //Import Libraries %>
<%@ page import="java.lang.*" %>
<%@ page import="ut.JAR.VRChemistry.*" %>
<%@ page import="java.sql.*" %>

<html>
	<head>
		<title> VR Chemistry Lab - Menu </title>
		<meta name="viewport" content="width=device-width, initial-scale=1.0">
		<link rel="stylesheet" href="responsive.css">
		<style>
			/* Estilo especial para los botones del menú */
			.menu-grid { display: flex; flex-direction: column; gap: 15px; margin-top: 20px; }
			.menu-item { display: block; text-align: center; padding: 15px; border: 1px solid #dcdcdc; border-radius: 6px; text-decoration: none; color: #555; font-weight: 500; transition: 0.2s; }
			.menu-item:hover { background-color: #fafafa; box-shadow: 0 4px 10px rgba(0,0,0,0.05); color: #000; }
		</style>
	</head>
	
	<body>
		<%
		if((session.getAttribute("userName") == null) || (session.getAttribute("currentPage")==null)){
			session.setAttribute("currentPage", null);
			session.setAttribute("userName",null);
			response.sendRedirect("VRC_Login.html");
		} else{
			String currentPage="VRC_Menuelement.jsp";
			String userName = session.getAttribute("userName").toString();
			String previousPage = session.getAttribute("currentPage").toString();
			
			try{
				applicationDBAuthenticationGoodComplete appDBAuth = new applicationDBAuthenticationGoodComplete();
				ResultSet res=appDBAuth.verifyUser(userName, currentPage, previousPage);
				
				if(res.next()){
					session.setAttribute("currentPage", "VRC_Menuelement.jsp");
		%>
					<div class="form-card" style="max-width: 500px;">
						<img src="logo.png" alt="VR Chemistry Logo" style="width: 110px; display: block; margin: 0 auto 15px auto;">
						<h1> VR Chemistry Lab </h1>
						
						<div class="menu-grid">
						<%
						ResultSet menuRes = appDBAuth.menuElements(userName);
						String currentMenu="";
						while(menuRes.next()){
							if(currentMenu.compareTo(menuRes.getString(2)) != 0){
								currentMenu = menuRes.getString(2);
						%>
								<div style="font-size: 11px; color: #999; text-transform: uppercase; margin-top: 10px; text-align: left;"><%=currentMenu%></div>
						<%
							}
						%>
							<a href="<%=menuRes.getString(1)%>" class="menu-item"><%=menuRes.getString(3)%></a>
						<%
						} 
						%>
						</div>
						
						<div style="text-align: center; margin-top: 30px;">
							<form method="post" action="VRC_Menuelement.jsp">
								<input type="hidden" name="signout" value="Sign out"/>
								<button type="submit" class="btn-cancel" style="border:none; text-decoration:underline; background:transparent; width:auto;">Sign Out</button>
							</form>
						</div>
					</div>
		<%
					menuRes.close();
					String signout = request.getParameter("signout");
					if (signout != null) {
						session.setAttribute("currentPage", null);
						session.setAttribute("userName",null);
						response.sendRedirect("VRC_Login.html");
					}
				} else{
					session.setAttribute("userName", null);
					response.sendRedirect("VRC_Login.html");
				}
				res.close();
				appDBAuth.close();
			}catch(Exception e){
				e.printStackTrace();
				response.sendRedirect("VRC_Login.html");
			}
		}
		%>
	</body>
</html>