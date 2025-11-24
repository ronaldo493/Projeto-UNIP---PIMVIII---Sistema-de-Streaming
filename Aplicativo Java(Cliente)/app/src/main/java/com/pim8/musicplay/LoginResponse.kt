package com.pim8.musicplay

import com.google.gson.annotations.SerializedName

data class LoginResponse(
    @SerializedName("token") val token: String,
    @SerializedName("usuario") val user: User
)

data class User(
    @SerializedName("id") val id: Int,
    @SerializedName("nome") val name: String,
    @SerializedName("email") val email: String
)
