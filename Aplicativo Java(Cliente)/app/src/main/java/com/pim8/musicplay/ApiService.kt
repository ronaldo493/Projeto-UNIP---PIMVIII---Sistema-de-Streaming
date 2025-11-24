package com.pim8.musicplay

import com.google.gson.annotations.SerializedName
import retrofit2.Response
import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory
import retrofit2.http.Body
import retrofit2.http.GET
import retrofit2.http.Header
import retrofit2.http.POST
import retrofit2.http.PUT
import retrofit2.http.Path

// --- Data Classes para o Request e Response ---

data class LoginRequest(
    val email: String,
    @SerializedName("senha")
    val password: String
)

// Corpo do request para o endpoint de cadastro
data class RegisterRequest(
    val id: Int = 0, // A API espera um id, enviaremos 0
    val nome: String,
    val email: String,
    @SerializedName("senha")
    val password: String
)

// Corpo do request para o endpoint de atualização de usuário
data class UpdateUserRequest(
    val id: Int,
    val nome: String,
    val email: String,
    @SerializedName("senha")
    val password: String? // Senha é opcional, não estamos mudando aqui
)

// Corpo do request para o endpoint de postagem de comentário
data class PostCommentRequest(
    val playlistID: Int,
    val usuarioID: Int,
    val texto: String,
    val nomeUsuario: String
)

// Resposta do cadastro (pode ser ajustada)
data class RegisterResponse(
    val id: Int,
    val nome: String,
    val email: String
)

// --- Interface da API ---

interface ApiService {
    @POST("/auth/login")
    suspend fun login(@Body request: LoginRequest): Response<LoginResponse>

    @POST("/usuarios")
    suspend fun registerUser(@Body request: RegisterRequest): Response<RegisterResponse>

    @PUT("/usuarios/{id}")
    suspend fun updateUser(
        @Header("Authorization") token: String,
        @Path("id") id: Int,
        @Body request: UpdateUserRequest
    ): Response<User>

    @GET("/conteudo/conteudo")
    suspend fun getConteudos(@Header("Authorization") token: String): Response<List<Conteudo>>

    @GET("/conteudo/top10")
    suspend fun getTop10Conteudos(@Header("Authorization") token: String): Response<List<Conteudo>>

    @GET("/playlist/todasplaylists")
    suspend fun getPlaylists(@Header("Authorization") token: String): Response<List<Playlist>>

    @GET("/playlist/playlist/{id}")
    suspend fun getPlaylistDetails(
        @Header("Authorization") token: String,
        @Path("id") id: Int
    ): Response<PlaylistDetails>

    @GET("/playlist/comentario/{playlistId}")
    suspend fun getPlaylistComments(
        @Header("Authorization") token: String,
        @Path("playlistId") playlistId: Int
    ): Response<List<Comment>>

    @POST("/playlist/comentario")
    suspend fun postPlaylistComment(
        @Header("Authorization") token: String,
        @Body request: PostCommentRequest
    ): Response<Comment>
}

// --- Objeto Singleton para criar a instância do Retrofit ---

object RetrofitClient {
    // No emulador, localhost é 10.0.2.2
    // Ajuste a porta se necessário
    private const val BASE_URL = "http://10.0.2.2:5010/"

    val instance: ApiService by lazy {
        val retrofit = Retrofit.Builder()
            .baseUrl(BASE_URL)
            .addConverterFactory(GsonConverterFactory.create())
            .build()
        retrofit.create(ApiService::class.java)
    }
}
