package ut.JAR.VRChemistry.API;

import java.io.IOException;
import java.io.PrintWriter;
import java.sql.Connection;
import java.sql.PreparedStatement;
import java.sql.Timestamp;
import java.time.LocalDateTime;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import com.google.gson.Gson;
import ut.JAR.VRChemistry.MySQLCompleteConnector;

@WebServlet("/api/saveGrade")
public class APISaveGradeServlet extends HttpServlet {

    // Estructura del JSON que envía Unity
    class GradeRequest {
        String studentId;
        String quizId;
        int score;
        int maxScore;
    }

    // Estructura de la respuesta
    class GradeResponse {
        boolean success;
        String message;
    }

    @Override
    protected void doPost(HttpServletRequest request, HttpServletResponse response) 
            throws ServletException, IOException {
        
        response.setContentType("application/json");
        response.setCharacterEncoding("UTF-8");
        response.setHeader("Access-Control-Allow-Origin", "*");

        PrintWriter out = response.getWriter();
        Gson gson = new Gson();

        try {
            // 1. Leer el JSON que envía Unity
            GradeRequest req = gson.fromJson(request.getReader(), GradeRequest.class);
            GradeResponse res = new GradeResponse();

            if (req.studentId == null || req.quizId == null) {
                res.success = false;
                res.message = "Faltan datos (studentId o quizId).";
                out.print(gson.toJson(res));
                return;
            }

            // 2. Conectar a la base de datos
            MySQLCompleteConnector connector = new MySQLCompleteConnector();
            connector.doConnection();
            Connection conn = connector.getConnection();

            if (conn != null) {
                // Generamos un ID de intento único
                String attemptId = "ATT-" + System.currentTimeMillis();
                Timestamp now = Timestamp.valueOf(LocalDateTime.now());

                // 3. Insertar en la tabla quizAttempt
                String sql = "INSERT INTO quizAttempt (studentId, quizId, attemptId, score, maxScore, attemptDate) VALUES (?, ?, ?, ?, ?, ?)";
                PreparedStatement pstmt = conn.prepareStatement(sql);
                pstmt.setString(1, req.studentId);
                pstmt.setString(2, req.quizId);
                pstmt.setString(3, attemptId);
                pstmt.setInt(4, req.score);
                pstmt.setInt(5, req.maxScore);
                pstmt.setTimestamp(6, now);

                int rows = pstmt.executeUpdate();
                if (rows > 0) {
                    res.success = true;
                    res.message = "Nota guardada exitosamente.";
                } else {
                    res.success = false;
                    res.message = "No se pudo guardar la nota.";
                }
                pstmt.close();
            } else {
                res.success = false;
                res.message = "Error de conexión a la base de datos.";
            }
            
            out.print(gson.toJson(res));
            connector.closeConnection();

        } catch (Exception e) {
            e.printStackTrace();
            response.setStatus(HttpServletResponse.SC_INTERNAL_SERVER_ERROR);
            out.print("{\"success\": false, \"message\": \"Error en el servidor: " + e.getMessage() + "\"}");
        }
    }

    // Permitir peticiones OPTIONS (CORS)
    @Override
    protected void doOptions(HttpServletRequest request, HttpServletResponse response) 
            throws ServletException, IOException {
        response.setHeader("Access-Control-Allow-Origin", "*");
        response.setHeader("Access-Control-Allow-Methods", "POST, GET, OPTIONS");
        response.setHeader("Access-Control-Allow-Headers", "Content-Type");
        response.setStatus(HttpServletResponse.SC_OK);
    }
}