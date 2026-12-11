package ut.JAR.VRChemistry.API;

import java.io.IOException;
import java.io.PrintWriter;
import java.sql.Connection;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import com.google.gson.Gson;
import ut.JAR.VRChemistry.MySQLCompleteConnector;

@WebServlet("/api/getQuizConfig")
public class APIGetQuizConfigServlet extends HttpServlet {

    // Clase para estructurar el JSON que enviaremos a Unity
    class QuizConfigResponse {
        boolean success;
        String message;
        String quizId;
        String kind;
        String tableScope;
        String[] categories;
        String[] symbols;
        String[] activityIds;
        int questionCount;
        int maxScore;
    }

    @Override
    protected void doGet(HttpServletRequest request, HttpServletResponse response) 
            throws ServletException, IOException {
        
        response.setContentType("application/json");
        response.setCharacterEncoding("UTF-8");
        response.setHeader("Access-Control-Allow-Origin", "*");

        PrintWriter out = response.getWriter();
        Gson gson = new Gson();
        String quizId = request.getParameter("id"); // Ej: TABLA

        if (quizId == null || quizId.isEmpty()) {
            out.print("{\"success\": false, \"message\": \"Falta el ID del quiz\"}");
            return;
        }

        try {
            MySQLCompleteConnector connector = new MySQLCompleteConnector();
            connector.doConnection();
            Connection conn = connector.getConnection();

            String sql = "SELECT * FROM quiz WHERE quizId = ?";
            PreparedStatement pstmt = conn.prepareStatement(sql);
            pstmt.setString(1, quizId);
            ResultSet rs = pstmt.executeQuery();

            QuizConfigResponse res = new QuizConfigResponse();

            if (rs.next()) {
                res.success = true;
                res.message = "OK";
                res.quizId = rs.getString("quizId");
                res.kind = rs.getString("kind");
                res.tableScope = rs.getString("tableScope");
                res.maxScore = rs.getInt("maxScore");
                res.questionCount = rs.getInt("questionCount");
                
                // Convertimos los strings separados por coma a Arrays
                res.categories = splitToArray(rs.getString("categories"));
                res.symbols = splitToArray(rs.getString("symbols"));
                res.activityIds = splitToArray(rs.getString("activityIds"));
            } else {
                res.success = false;
                res.message = "Quiz no encontrado.";
            }

            rs.close();
            pstmt.close();
            connector.closeConnection();
            out.print(gson.toJson(res));

        } catch (Exception e) {
            e.printStackTrace();
            response.setStatus(HttpServletResponse.SC_INTERNAL_SERVER_ERROR);
            out.print("{\"success\": false, \"message\": \"Error: " + e.getMessage() + "\"}");
        }
    }

    // Función auxiliar para convertir "A,B,C" en un array ["A", "B", "C"]
    private String[] splitToArray(String value) {
        if (value == null || value.trim().isEmpty()) return new String[0];
        return value.split(",");
    }
}