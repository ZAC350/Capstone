<% //Import Libraries %>
<%@ page import="java.lang.*" %>
<%@ page import="ut.JAR.VRChemistry.*" %>
<%@ page import="java.sql.*" %>
<%@ page import="java.util.*" %>
<%@ page contentType="text/html; charset=UTF-8" pageEncoding="UTF-8" %>

<html>
	<head>
		<title> Admin - Quiz Management </title>
		<meta name="viewport" content="width=device-width, initial-scale=1.0">
		<link rel="stylesheet" href="responsive.css">
		<style>
			/* --- ESTILOS PARA LOS CHECKBOXES --- */
			.checkbox-group {
				max-height: 150px;
				overflow-y: auto;
				border: 1px solid #ccc;
				border-radius: 4px;
				padding: 10px;
				background-color: #fafafa;
				margin-bottom: 15px;
			}
			.checkbox-item {
				display: flex;
				align-items: center;
				margin-bottom: 8px;
				font-size: 14px;
				color: #333;
				cursor: pointer;
			}
			.checkbox-item input[type="checkbox"] {
				margin-right: 10px;
				cursor: pointer;
				width: 16px;
				height: 16px;
			}
			.checkbox-item:hover { color: #000; }

			/* --- CORRECCIÓN PARA EL INPUT NUMBER --- */
			input[type="number"] {
				width: 100%;
				padding: 10px;
				border: 1px solid #ccc;
				border-radius: 4px;
				font-size: 14px;
				font-family: 'Roboto', Arial, sans-serif;
				background-color: #fff;
			}

			/* --- ESTILO PARA OCULTAR SECCIONES --- */
			.hidden-section {
				display: none;
			}

			/* --- BOTON DE LA TABLA (Delete) con el mismo estilo que "Back to Menu" --- */
			.inline-form { margin: 0; }
			.btn-action {
				display: inline-block;
				padding: 8px 16px;
				background-color: #f5f5f5;
				border: 1px solid #ccc;
				border-radius: 4px;
				color: #333;
				font-size: 13px;
				font-family: 'Roboto', Arial, sans-serif;
				cursor: pointer;
				transition: background-color .15s, border-color .15s;
			}
			.btn-action:hover {
				background-color: #e8e8e8;
				border-color: #bbb;
			}
			.btn-action.danger:hover {
				background-color: #fbeaea;
				border-color: #d9534f;
				color: #b52b27;
			}
			.section-title { margin-top: 30px; }
		</style>
	</head>
	<body>
		<div class="page-container">
			<div class="top-nav">
				<a href="VRC_Menuelement.jsp" class="btn-nav">Back to Menu</a>
			</div>
			
			<h1> Administrator Quiz Panel </h1>
			<p style="text-align: center; color: #666;">Review and edit Quizzes created by all teachers.</p>
			<hr>
			
			<%
			if((session.getAttribute("userName") == null) || (session.getAttribute("currentPage")==null)){
				response.sendRedirect("VRC_Login.html");
			}else{
				String currentPage="VRC_AdminQuiz.jsp";
				String userName = session.getAttribute("userName").toString();
				String previousPage = session.getAttribute("currentPage").toString();
				
				try{
					applicationDBAuthenticationGoodComplete appDBauth = new applicationDBAuthenticationGoodComplete();
					ResultSet res = appDBauth.verifyUser(userName, currentPage, previousPage);
					
					if(res.next()){
						session.setAttribute("currentPage","VRC_AdminQuiz.jsp");
						
						// --- LOGIC TO UPDATE QUIZ CONFIGURATION ---
						String action = request.getParameter("action");
						if(action != null && action.equals("update")){
							String quizId = request.getParameter("quizId");
							String tableScope = request.getParameter("tableScope");
							
							String[] categoriesArray = request.getParameterValues("categories");
							String categories = (categoriesArray != null) ? String.join(",", categoriesArray) : null;
							
							String[] symbolsArray = request.getParameterValues("symbols");
							String symbols = (symbolsArray != null) ? String.join(",", symbolsArray) : null;
							
							String[] activityIdsArray = request.getParameterValues("activityIds");
							String activityIds = (activityIdsArray != null) ? String.join(",", activityIdsArray) : null;

							// Las formulas se guardan en la misma columna activityIds (asi las lee Unity)
							String[] formulaIdsArray = request.getParameterValues("formulaIds");
							String formulaIds = (formulaIdsArray != null) ? String.join(",", formulaIdsArray) : null;

							String questionCountStr = request.getParameter("questionCount");
							int questionCount = (questionCountStr != null && !questionCountStr.isEmpty()) ? Integer.parseInt(questionCountStr) : 0;

							MySQLCompleteConnector conn = new MySQLCompleteConnector();
							conn.doConnection();

							// El tipo de quiz se lee de la base de datos (no del formulario)
							String quizKind = null;
							java.sql.PreparedStatement pstmtKind = conn.getConnection().prepareStatement("SELECT kind FROM quiz WHERE quizId=?");
							pstmtKind.setString(1, quizId);
							ResultSet kindRes = pstmtKind.executeQuery();
							if(kindRes.next()) quizKind = kindRes.getString("kind");
							kindRes.close();
							pstmtKind.close();

							if(quizKind == null){
								out.println("<div class='alert alert-error'>Quiz '" + quizId + "' was not found.</div>");
							}else{
								// Guardar solo los campos que aplican al tipo de quiz y al scope
								// (las secciones ocultas igual envian las casillas marcadas)
								if ("PeriodicTable".equals(quizKind)) {
									// Si marcaron casillas pero dejaron el scope en "All", lo deducimos
									if (tableScope == null || "All".equals(tableScope)) {
										if (categories != null && symbols == null) tableScope = "Categories";
										else if (symbols != null && categories == null) tableScope = "Symbols";
									}
									if ("Categories".equals(tableScope)) symbols = null;
									else if ("Symbols".equals(tableScope)) categories = null;
									else { categories = null; symbols = null; }
									activityIds = null;
								} else {
									tableScope = "All";
									categories = null;
									if ("Reaction".equals(quizKind)) symbols = null;
									else if ("ElectronShells".equals(quizKind)) activityIds = null;
									else { symbols = null; activityIds = formulaIds; } // Formula
								}

								String sql = "UPDATE quiz SET tableScope=?, categories=?, symbols=?, activityIds=?, questionCount=? WHERE quizId=?";
								java.sql.PreparedStatement pstmt = conn.getConnection().prepareStatement(sql);
								pstmt.setString(1, tableScope);
								pstmt.setString(2, categories);
								pstmt.setString(3, symbols);
								pstmt.setString(4, activityIds);
								pstmt.setInt(5, questionCount);
								pstmt.setString(6, quizId);

								int rows = pstmt.executeUpdate();
								if(rows > 0){ 
									out.println("<div class='alert alert-success'>Quiz '" + quizId + "' updated successfully!</div>"); 
								}else{ 
									out.println("<div class='alert alert-error'>Error updating the quiz.</div>"); 
								}
								pstmt.close();
							}
							conn.closeConnection();
						}

						// --- DELETE (el admin puede borrar cualquier quiz que no tenga notas) ---
						if(action != null && action.equals("delete")){
							String quizId = request.getParameter("quizId");
							MySQLCompleteConnector connDel = new MySQLCompleteConnector();
							connDel.doConnection();

							int attempts = 0;
							java.sql.PreparedStatement pc = connDel.getConnection().prepareStatement("SELECT COUNT(*) FROM quizAttempt WHERE quizId=?");
							pc.setString(1, quizId);
							ResultSet rc = pc.executeQuery();
							if(rc.next()) attempts = rc.getInt(1);
							rc.close(); pc.close();

							if(attempts > 0){
								out.println("<div class='alert alert-error'>Quiz '" + quizId + "' has " + attempts + " student grade(s) and cannot be deleted.</div>");
							}else{
								java.sql.PreparedStatement pd = connDel.getConnection().prepareStatement("DELETE FROM quiz WHERE quizId=?");
								pd.setString(1, quizId);
								int rows = pd.executeUpdate();
								pd.close();
								if(rows > 0) out.println("<div class='alert alert-success'>Quiz '" + quizId + "' deleted.</div>");
								else out.println("<div class='alert alert-error'>Quiz '" + quizId + "' was not found.</div>");
							}
							connDel.closeConnection();
						}

						// --- LISTA DE QUIZZES (para la tabla y para el dropdown) ---
						List<String[]> quizzes = new ArrayList<String[]>();
						MySQLCompleteConnector connList = new MySQLCompleteConnector();
						connList.doConnection();
						String sqlList = "SELECT q.quizId, q.title, q.kind, q.tableScope, q.questionCount, u.name, " +
							"(SELECT COUNT(*) FROM quizAttempt qa WHERE qa.quizId = q.quizId) AS attempts " +
							"FROM quiz q LEFT JOIN user u ON q.ownerId = u.userId ORDER BY q.quizId";
						java.sql.PreparedStatement pstmtList = connList.getConnection().prepareStatement(sqlList);
						ResultSet quizzesRes = pstmtList.executeQuery();
						while(quizzesRes.next()){
							quizzes.add(new String[]{
								quizzesRes.getString("quizId"),
								quizzesRes.getString("title"),
								quizzesRes.getString("kind"),
								quizzesRes.getString("tableScope"),
								String.valueOf(quizzesRes.getInt("questionCount")),
								quizzesRes.getString("name") != null ? quizzesRes.getString("name") : "System",
								String.valueOf(quizzesRes.getInt("attempts"))
							});
						}
						quizzesRes.close();
						pstmtList.close();
						connList.closeConnection();
			%>
						<!-- QUIZZES TABLE -->
						<h3 class="section-title">Current Quizzes</h3>
						<div class="table-responsive" style="margin-bottom: 40px;">
							<table>
								<tr>
									<th>Quiz ID</th>
									<th>Title</th>
									<th>Type</th>
									<th>Scope</th>
									<th>Questions</th>
									<th>Created By</th>
									<th>Grades</th>
									<th>Actions</th>
								</tr>
								<%
								for(String[] q : quizzes){
								%>
								<tr>
									<td><%=q[0]%></td>
									<td><%=q[1]%></td>
									<td><%=q[2]%></td>
									<td><%=q[3] != null ? q[3] : "All"%></td>
									<td><%="0".equals(q[4]) ? "All" : q[4]%></td>
									<td><%=q[5]%></td>
									<td><%=q[6]%></td>
									<td>
										<form method="post" action="VRC_AdminQuiz.jsp" class="inline-form"
											  onsubmit="return confirm('Delete this quiz? This cannot be undone.');">
											<input type="hidden" name="action" value="delete"/>
											<input type="hidden" name="quizId" value="<%=q[0]%>"/>
											<button type="submit" class="btn-action danger">Delete</button>
										</form>
									</td>
								</tr>
								<%
								}
								if(quizzes.isEmpty()){ 
									out.println("<tr><td colspan='8' style='text-align:center;'>No quizzes created yet.</td></tr>"); 
								}
								%>
							</table>
						</div>

						<h3 class="section-title">Edit Quiz Configuration</h3>
						<!-- EDIT FORM -->
						<div class="form-card" style="max-width: 100%; margin: 0 auto;">
							<form method="post" action="VRC_AdminQuiz.jsp">
								<input type="hidden" name="action" value="update"/>
								
								<!-- El tipo de quiz sale del quiz escogido (data-kind) -->
								<div class="input-group">
									<label>Quiz to Edit:</label>
									<select name="quizId" id="quizSelect" onchange="updateFormVisibility()" required>
										<%
										for(String[] q : quizzes){
										%>
										<option value="<%=q[0]%>" data-kind="<%=q[2]%>"><%=q[1]%> (<%=q[0]%> / <%=q[2]%>)</option>
										<%
										}
										%>
									</select>
								</div>
								
								<!-- SECCIÓN: TABLE SCOPE (Solo Tabla) -->
								<div class="input-group" id="section-tableScope">
									<label>Table Scope (Periodic Table only):</label>
									<select name="tableScope" id="tableScopeSelect">
										<option value="All">All</option>
										<option value="Categories">Categories</option>
										<option value="Symbols">Symbols</option>
									</select>
								</div>
								
								<!-- SECCIÓN: CATEGORIES (Solo Tabla) -->
								<div class="input-group" id="section-categories">
									<label>Categories (Click to select):</label>
									<div class="checkbox-group">
										<label class="checkbox-item"><input type="checkbox" name="categories" value="AlkaliMetal"> Alkali Metal</label>
										<label class="checkbox-item"><input type="checkbox" name="categories" value="AlkalineEarthMetal"> Alkaline Earth Metal</label>
										<label class="checkbox-item"><input type="checkbox" name="categories" value="TransitionMetal"> Transition Metal</label>
										<label class="checkbox-item"><input type="checkbox" name="categories" value="PostTransitionMetal"> Post-Transition Metal</label>
										<label class="checkbox-item"><input type="checkbox" name="categories" value="Metalloid"> Metalloid</label>
										<label class="checkbox-item"><input type="checkbox" name="categories" value="ReactiveNonmetal"> Reactive Nonmetal</label>
										<label class="checkbox-item"><input type="checkbox" name="categories" value="Halogen"> Halogen</label>
										<label class="checkbox-item"><input type="checkbox" name="categories" value="NobleGas"> Noble Gas</label>
										<label class="checkbox-item"><input type="checkbox" name="categories" value="Lanthanide"> Lanthanide</label>
										<label class="checkbox-item"><input type="checkbox" name="categories" value="Actinide"> Actinide</label>
										<label class="checkbox-item"><input type="checkbox" name="categories" value="Unknown"> Unknown (113-118)</label>
									</div>
								</div>
								
								<!-- SECCIÓN: SYMBOLS (Tabla: 118 elementos / Electrones: primeros 20) -->
								<div class="input-group" id="section-symbols">
									<label>Symbols (Click to select):</label>
									<div class="checkbox-group">
										<label class="checkbox-item" data-z="1"><input type="checkbox" name="symbols" value="H"> 1. Hydrogen (H)</label>
										<label class="checkbox-item" data-z="2"><input type="checkbox" name="symbols" value="He"> 2. Helium (He)</label>
										<label class="checkbox-item" data-z="3"><input type="checkbox" name="symbols" value="Li"> 3. Lithium (Li)</label>
										<label class="checkbox-item" data-z="4"><input type="checkbox" name="symbols" value="Be"> 4. Beryllium (Be)</label>
										<label class="checkbox-item" data-z="5"><input type="checkbox" name="symbols" value="B"> 5. Boron (B)</label>
										<label class="checkbox-item" data-z="6"><input type="checkbox" name="symbols" value="C"> 6. Carbon (C)</label>
										<label class="checkbox-item" data-z="7"><input type="checkbox" name="symbols" value="N"> 7. Nitrogen (N)</label>
										<label class="checkbox-item" data-z="8"><input type="checkbox" name="symbols" value="O"> 8. Oxygen (O)</label>
										<label class="checkbox-item" data-z="9"><input type="checkbox" name="symbols" value="F"> 9. Fluorine (F)</label>
										<label class="checkbox-item" data-z="10"><input type="checkbox" name="symbols" value="Ne"> 10. Neon (Ne)</label>
										<label class="checkbox-item" data-z="11"><input type="checkbox" name="symbols" value="Na"> 11. Sodium (Na)</label>
										<label class="checkbox-item" data-z="12"><input type="checkbox" name="symbols" value="Mg"> 12. Magnesium (Mg)</label>
										<label class="checkbox-item" data-z="13"><input type="checkbox" name="symbols" value="Al"> 13. Aluminium (Al)</label>
										<label class="checkbox-item" data-z="14"><input type="checkbox" name="symbols" value="Si"> 14. Silicon (Si)</label>
										<label class="checkbox-item" data-z="15"><input type="checkbox" name="symbols" value="P"> 15. Phosphorus (P)</label>
										<label class="checkbox-item" data-z="16"><input type="checkbox" name="symbols" value="S"> 16. Sulfur (S)</label>
										<label class="checkbox-item" data-z="17"><input type="checkbox" name="symbols" value="Cl"> 17. Chlorine (Cl)</label>
										<label class="checkbox-item" data-z="18"><input type="checkbox" name="symbols" value="Ar"> 18. Argon (Ar)</label>
										<label class="checkbox-item" data-z="19"><input type="checkbox" name="symbols" value="K"> 19. Potassium (K)</label>
										<label class="checkbox-item" data-z="20"><input type="checkbox" name="symbols" value="Ca"> 20. Calcium (Ca)</label>
										<label class="checkbox-item" data-z="21"><input type="checkbox" name="symbols" value="Sc"> 21. Scandium (Sc)</label>
										<label class="checkbox-item" data-z="22"><input type="checkbox" name="symbols" value="Ti"> 22. Titanium (Ti)</label>
										<label class="checkbox-item" data-z="23"><input type="checkbox" name="symbols" value="V"> 23. Vanadium (V)</label>
										<label class="checkbox-item" data-z="24"><input type="checkbox" name="symbols" value="Cr"> 24. Chromium (Cr)</label>
										<label class="checkbox-item" data-z="25"><input type="checkbox" name="symbols" value="Mn"> 25. Manganese (Mn)</label>
										<label class="checkbox-item" data-z="26"><input type="checkbox" name="symbols" value="Fe"> 26. Iron (Fe)</label>
										<label class="checkbox-item" data-z="27"><input type="checkbox" name="symbols" value="Co"> 27. Cobalt (Co)</label>
										<label class="checkbox-item" data-z="28"><input type="checkbox" name="symbols" value="Ni"> 28. Nickel (Ni)</label>
										<label class="checkbox-item" data-z="29"><input type="checkbox" name="symbols" value="Cu"> 29. Copper (Cu)</label>
										<label class="checkbox-item" data-z="30"><input type="checkbox" name="symbols" value="Zn"> 30. Zinc (Zn)</label>
										<label class="checkbox-item" data-z="31"><input type="checkbox" name="symbols" value="Ga"> 31. Gallium (Ga)</label>
										<label class="checkbox-item" data-z="32"><input type="checkbox" name="symbols" value="Ge"> 32. Germanium (Ge)</label>
										<label class="checkbox-item" data-z="33"><input type="checkbox" name="symbols" value="As"> 33. Arsenic (As)</label>
										<label class="checkbox-item" data-z="34"><input type="checkbox" name="symbols" value="Se"> 34. Selenium (Se)</label>
										<label class="checkbox-item" data-z="35"><input type="checkbox" name="symbols" value="Br"> 35. Bromine (Br)</label>
										<label class="checkbox-item" data-z="36"><input type="checkbox" name="symbols" value="Kr"> 36. Krypton (Kr)</label>
										<label class="checkbox-item" data-z="37"><input type="checkbox" name="symbols" value="Rb"> 37. Rubidium (Rb)</label>
										<label class="checkbox-item" data-z="38"><input type="checkbox" name="symbols" value="Sr"> 38. Strontium (Sr)</label>
										<label class="checkbox-item" data-z="39"><input type="checkbox" name="symbols" value="Y"> 39. Yttrium (Y)</label>
										<label class="checkbox-item" data-z="40"><input type="checkbox" name="symbols" value="Zr"> 40. Zirconium (Zr)</label>
										<label class="checkbox-item" data-z="41"><input type="checkbox" name="symbols" value="Nb"> 41. Niobium (Nb)</label>
										<label class="checkbox-item" data-z="42"><input type="checkbox" name="symbols" value="Mo"> 42. Molybdenum (Mo)</label>
										<label class="checkbox-item" data-z="43"><input type="checkbox" name="symbols" value="Tc"> 43. Technetium (Tc)</label>
										<label class="checkbox-item" data-z="44"><input type="checkbox" name="symbols" value="Ru"> 44. Ruthenium (Ru)</label>
										<label class="checkbox-item" data-z="45"><input type="checkbox" name="symbols" value="Rh"> 45. Rhodium (Rh)</label>
										<label class="checkbox-item" data-z="46"><input type="checkbox" name="symbols" value="Pd"> 46. Palladium (Pd)</label>
										<label class="checkbox-item" data-z="47"><input type="checkbox" name="symbols" value="Ag"> 47. Silver (Ag)</label>
										<label class="checkbox-item" data-z="48"><input type="checkbox" name="symbols" value="Cd"> 48. Cadmium (Cd)</label>
										<label class="checkbox-item" data-z="49"><input type="checkbox" name="symbols" value="In"> 49. Indium (In)</label>
										<label class="checkbox-item" data-z="50"><input type="checkbox" name="symbols" value="Sn"> 50. Tin (Sn)</label>
										<label class="checkbox-item" data-z="51"><input type="checkbox" name="symbols" value="Sb"> 51. Antimony (Sb)</label>
										<label class="checkbox-item" data-z="52"><input type="checkbox" name="symbols" value="Te"> 52. Tellurium (Te)</label>
										<label class="checkbox-item" data-z="53"><input type="checkbox" name="symbols" value="I"> 53. Iodine (I)</label>
										<label class="checkbox-item" data-z="54"><input type="checkbox" name="symbols" value="Xe"> 54. Xenon (Xe)</label>
										<label class="checkbox-item" data-z="55"><input type="checkbox" name="symbols" value="Cs"> 55. Cesium (Cs)</label>
										<label class="checkbox-item" data-z="56"><input type="checkbox" name="symbols" value="Ba"> 56. Barium (Ba)</label>
										<label class="checkbox-item" data-z="57"><input type="checkbox" name="symbols" value="La"> 57. Lanthanum (La)</label>
										<label class="checkbox-item" data-z="58"><input type="checkbox" name="symbols" value="Ce"> 58. Cerium (Ce)</label>
										<label class="checkbox-item" data-z="59"><input type="checkbox" name="symbols" value="Pr"> 59. Praseodymium (Pr)</label>
										<label class="checkbox-item" data-z="60"><input type="checkbox" name="symbols" value="Nd"> 60. Neodymium (Nd)</label>
										<label class="checkbox-item" data-z="61"><input type="checkbox" name="symbols" value="Pm"> 61. Promethium (Pm)</label>
										<label class="checkbox-item" data-z="62"><input type="checkbox" name="symbols" value="Sm"> 62. Samarium (Sm)</label>
										<label class="checkbox-item" data-z="63"><input type="checkbox" name="symbols" value="Eu"> 63. Europium (Eu)</label>
										<label class="checkbox-item" data-z="64"><input type="checkbox" name="symbols" value="Gd"> 64. Gadolinium (Gd)</label>
										<label class="checkbox-item" data-z="65"><input type="checkbox" name="symbols" value="Tb"> 65. Terbium (Tb)</label>
										<label class="checkbox-item" data-z="66"><input type="checkbox" name="symbols" value="Dy"> 66. Dysprosium (Dy)</label>
										<label class="checkbox-item" data-z="67"><input type="checkbox" name="symbols" value="Ho"> 67. Holmium (Ho)</label>
										<label class="checkbox-item" data-z="68"><input type="checkbox" name="symbols" value="Er"> 68. Erbium (Er)</label>
										<label class="checkbox-item" data-z="69"><input type="checkbox" name="symbols" value="Tm"> 69. Thulium (Tm)</label>
										<label class="checkbox-item" data-z="70"><input type="checkbox" name="symbols" value="Yb"> 70. Ytterbium (Yb)</label>
										<label class="checkbox-item" data-z="71"><input type="checkbox" name="symbols" value="Lu"> 71. Lutetium (Lu)</label>
										<label class="checkbox-item" data-z="72"><input type="checkbox" name="symbols" value="Hf"> 72. Hafnium (Hf)</label>
										<label class="checkbox-item" data-z="73"><input type="checkbox" name="symbols" value="Ta"> 73. Tantalum (Ta)</label>
										<label class="checkbox-item" data-z="74"><input type="checkbox" name="symbols" value="W"> 74. Tungsten (W)</label>
										<label class="checkbox-item" data-z="75"><input type="checkbox" name="symbols" value="Re"> 75. Rhenium (Re)</label>
										<label class="checkbox-item" data-z="76"><input type="checkbox" name="symbols" value="Os"> 76. Osmium (Os)</label>
										<label class="checkbox-item" data-z="77"><input type="checkbox" name="symbols" value="Ir"> 77. Iridium (Ir)</label>
										<label class="checkbox-item" data-z="78"><input type="checkbox" name="symbols" value="Pt"> 78. Platinum (Pt)</label>
										<label class="checkbox-item" data-z="79"><input type="checkbox" name="symbols" value="Au"> 79. Gold (Au)</label>
										<label class="checkbox-item" data-z="80"><input type="checkbox" name="symbols" value="Hg"> 80. Mercury (Hg)</label>
										<label class="checkbox-item" data-z="81"><input type="checkbox" name="symbols" value="Tl"> 81. Thallium (Tl)</label>
										<label class="checkbox-item" data-z="82"><input type="checkbox" name="symbols" value="Pb"> 82. Lead (Pb)</label>
										<label class="checkbox-item" data-z="83"><input type="checkbox" name="symbols" value="Bi"> 83. Bismuth (Bi)</label>
										<label class="checkbox-item" data-z="84"><input type="checkbox" name="symbols" value="Po"> 84. Polonium (Po)</label>
										<label class="checkbox-item" data-z="85"><input type="checkbox" name="symbols" value="At"> 85. Astatine (At)</label>
										<label class="checkbox-item" data-z="86"><input type="checkbox" name="symbols" value="Rn"> 86. Radon (Rn)</label>
										<label class="checkbox-item" data-z="87"><input type="checkbox" name="symbols" value="Fr"> 87. Francium (Fr)</label>
										<label class="checkbox-item" data-z="88"><input type="checkbox" name="symbols" value="Ra"> 88. Radium (Ra)</label>
										<label class="checkbox-item" data-z="89"><input type="checkbox" name="symbols" value="Ac"> 89. Actinium (Ac)</label>
										<label class="checkbox-item" data-z="90"><input type="checkbox" name="symbols" value="Th"> 90. Thorium (Th)</label>
										<label class="checkbox-item" data-z="91"><input type="checkbox" name="symbols" value="Pa"> 91. Protactinium (Pa)</label>
										<label class="checkbox-item" data-z="92"><input type="checkbox" name="symbols" value="U"> 92. Uranium (U)</label>
										<label class="checkbox-item" data-z="93"><input type="checkbox" name="symbols" value="Np"> 93. Neptunium (Np)</label>
										<label class="checkbox-item" data-z="94"><input type="checkbox" name="symbols" value="Pu"> 94. Plutonium (Pu)</label>
										<label class="checkbox-item" data-z="95"><input type="checkbox" name="symbols" value="Am"> 95. Americium (Am)</label>
										<label class="checkbox-item" data-z="96"><input type="checkbox" name="symbols" value="Cm"> 96. Curium (Cm)</label>
										<label class="checkbox-item" data-z="97"><input type="checkbox" name="symbols" value="Bk"> 97. Berkelium (Bk)</label>
										<label class="checkbox-item" data-z="98"><input type="checkbox" name="symbols" value="Cf"> 98. Californium (Cf)</label>
										<label class="checkbox-item" data-z="99"><input type="checkbox" name="symbols" value="Es"> 99. Einsteinium (Es)</label>
										<label class="checkbox-item" data-z="100"><input type="checkbox" name="symbols" value="Fm"> 100. Fermium (Fm)</label>
										<label class="checkbox-item" data-z="101"><input type="checkbox" name="symbols" value="Md"> 101. Mendelevium (Md)</label>
										<label class="checkbox-item" data-z="102"><input type="checkbox" name="symbols" value="No"> 102. Nobelium (No)</label>
										<label class="checkbox-item" data-z="103"><input type="checkbox" name="symbols" value="Lr"> 103. Lawrencium (Lr)</label>
										<label class="checkbox-item" data-z="104"><input type="checkbox" name="symbols" value="Rf"> 104. Rutherfordium (Rf)</label>
										<label class="checkbox-item" data-z="105"><input type="checkbox" name="symbols" value="Db"> 105. Dubnium (Db)</label>
										<label class="checkbox-item" data-z="106"><input type="checkbox" name="symbols" value="Sg"> 106. Seaborgium (Sg)</label>
										<label class="checkbox-item" data-z="107"><input type="checkbox" name="symbols" value="Bh"> 107. Bohrium (Bh)</label>
										<label class="checkbox-item" data-z="108"><input type="checkbox" name="symbols" value="Hs"> 108. Hassium (Hs)</label>
										<label class="checkbox-item" data-z="109"><input type="checkbox" name="symbols" value="Mt"> 109. Meitnerium (Mt)</label>
										<label class="checkbox-item" data-z="110"><input type="checkbox" name="symbols" value="Ds"> 110. Darmstadtium (Ds)</label>
										<label class="checkbox-item" data-z="111"><input type="checkbox" name="symbols" value="Rg"> 111. Roentgenium (Rg)</label>
										<label class="checkbox-item" data-z="112"><input type="checkbox" name="symbols" value="Cn"> 112. Copernicium (Cn)</label>
										<label class="checkbox-item" data-z="113"><input type="checkbox" name="symbols" value="Nh"> 113. Nihonium (Nh)</label>
										<label class="checkbox-item" data-z="114"><input type="checkbox" name="symbols" value="Fl"> 114. Flerovium (Fl)</label>
										<label class="checkbox-item" data-z="115"><input type="checkbox" name="symbols" value="Mc"> 115. Moscovium (Mc)</label>
										<label class="checkbox-item" data-z="116"><input type="checkbox" name="symbols" value="Lv"> 116. Livermorium (Lv)</label>
										<label class="checkbox-item" data-z="117"><input type="checkbox" name="symbols" value="Ts"> 117. Tennessine (Ts)</label>
										<label class="checkbox-item" data-z="118"><input type="checkbox" name="symbols" value="Og"> 118. Oganesson (Og)</label>
									</div>
								</div>
								
								<!-- SECCIÓN: ACTIVITY IDS (Solo Reacciones) -->
								<div class="input-group" id="section-activityIds">
									<label>Reactions (Click to select):</label>
									<div class="checkbox-group">
										<label class="checkbox-item"><input type="checkbox" name="activityIds" value="gas-bubbles"> Carbon dioxide bubbles</label>
										<label class="checkbox-item"><input type="checkbox" name="activityIds" value="oxygen-foam"> Oxygen foam</label>
										<label class="checkbox-item"><input type="checkbox" name="activityIds" value="neutralisation"> Acid-base colour change</label>
										<label class="checkbox-item"><input type="checkbox" name="activityIds" value="precipitate"> Cloudy precipitate</label>
										<label class="checkbox-item"><input type="checkbox" name="activityIds" value="virtual-explosion"> Hydrogen-oxygen virtual explosion</label>
										<label class="checkbox-item"><input type="checkbox" name="activityIds" value="copper-displacement"> Copper displacement</label>
									</div>
								</div>
								
								<!-- SECCIÓN: FORMULAS (Solo Formulas) -->
								<div class="input-group" id="section-formulas">
									<label>Formulas (Click to select):</label>
									<div class="checkbox-group">
										<label class="checkbox-item"><input type="checkbox" name="formulaIds" value="CaCO3"> CaCO3 (Calcium carbonate)</label>
										<label class="checkbox-item"><input type="checkbox" name="formulaIds" value="CH4"> CH4 (Methane)</label>
										<label class="checkbox-item"><input type="checkbox" name="formulaIds" value="CO2"> CO2 (Carbon dioxide)</label>
										<label class="checkbox-item"><input type="checkbox" name="formulaIds" value="H2O"> H2O (Water)</label>
										<label class="checkbox-item"><input type="checkbox" name="formulaIds" value="H2O2"> H2O2 (Hydrogen peroxide)</label>
										<label class="checkbox-item"><input type="checkbox" name="formulaIds" value="NaCl"> NaCl (Sodium chloride)</label>
										<label class="checkbox-item"><input type="checkbox" name="formulaIds" value="NH3"> NH3 (Ammonia)</label>
										<label class="checkbox-item"><input type="checkbox" name="formulaIds" value="O2"> O2 (Oxygen)</label>
									</div>
								</div>
								
								<div class="input-group">
									<label>Number of Questions (0 = All):</label>
									<input type="number" name="questionCount" value="0" min="0"/>
								</div>
								
								<button type="submit" class="btn-submit">Save Configuration</button>
							</form>
						</div>
			<%
					}else{ session.setAttribute("userName", null); response.sendRedirect("VRC_Login.html"); }
					res.close(); appDBauth.close();
				}catch(Exception e){ 
					e.printStackTrace(); 
					out.println("<div class='alert alert-error'>Database Error: " + e.getMessage() + "</div>"); 
				}
			}
			%>
		</div>

		<!-- SCRIPT PARA OCULTAR/MOSTRAR SECCIONES -->
		<script>
			function updateFormVisibility() {
				var select = document.getElementById("quizSelect");
				if (!select || select.selectedIndex < 0) return;
				var kind = select.options[select.selectedIndex].getAttribute("data-kind");
				
				var secTableScope = document.getElementById("section-tableScope");
				var secCategories = document.getElementById("section-categories");
				var secSymbols = document.getElementById("section-symbols");
				var secActivityIds = document.getElementById("section-activityIds");
				var secFormulas = document.getElementById("section-formulas");

				// Ocultar todas por defecto
				secTableScope.classList.add("hidden-section");
				secCategories.classList.add("hidden-section");
				secSymbols.classList.add("hidden-section");
				secActivityIds.classList.add("hidden-section");
				secFormulas.classList.add("hidden-section");

				// Mostrar las que correspondan al tipo de Quiz
				if (kind === "PeriodicTable") {
					secTableScope.classList.remove("hidden-section");
					secCategories.classList.remove("hidden-section");
					secSymbols.classList.remove("hidden-section");
				} else if (kind === "Reaction") {
					secActivityIds.classList.remove("hidden-section");
				} else if (kind === "ElectronShells") {
					secSymbols.classList.remove("hidden-section");
				} else if (kind === "Formula") {
					secFormulas.classList.remove("hidden-section");
				}

				// Electron Shells solo tiene los primeros 20 atomos en Unity:
				// ocultamos (y desmarcamos) los simbolos del 21 en adelante
				var items = document.querySelectorAll("#section-symbols .checkbox-item");
				for (var i = 0; i < items.length; i++) {
					var tooHigh = kind === "ElectronShells" && parseInt(items[i].getAttribute("data-z")) > 20;
					items[i].style.display = tooHigh ? "none" : "";
					if (tooHigh) items[i].querySelector("input").checked = false;
				}
			}

			// Ejecutar al cargar la página para que se ajuste al primer quiz de la lista
			document.addEventListener("DOMContentLoaded", function() {
				updateFormVisibility();

				// Al marcar una categoria o un simbolo, el Table Scope cambia solo
				// (Unity no acepta categorias y simbolos a la vez)
				var scope = document.getElementById("tableScopeSelect");
				document.querySelectorAll('input[name="categories"]').forEach(function(box) {
					box.addEventListener("change", function() {
						if (!box.checked) return;
						scope.value = "Categories";
						document.querySelectorAll('input[name="symbols"]').forEach(function(s) { s.checked = false; });
					});
				});
				document.querySelectorAll('input[name="symbols"]').forEach(function(box) {
					box.addEventListener("change", function() {
						var kind = document.getElementById("quizKindSelect") ? document.getElementById("quizKindSelect").value : null;
						var sel = document.getElementById("quizSelect");
						if (sel && sel.selectedIndex >= 0) kind = sel.options[sel.selectedIndex].getAttribute("data-kind");
						if (!box.checked || kind !== "PeriodicTable") return;
						scope.value = "Symbols";
						document.querySelectorAll('input[name="categories"]').forEach(function(c) { c.checked = false; });
					});
				});
			});
		</script>
	</body>
</html>