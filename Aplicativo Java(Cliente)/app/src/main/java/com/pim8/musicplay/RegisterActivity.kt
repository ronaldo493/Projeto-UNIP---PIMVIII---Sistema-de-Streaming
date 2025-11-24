package com.pim8.musicplay

import android.content.Intent
import android.os.Bundle
import android.widget.Toast
import androidx.appcompat.app.AppCompatActivity
import androidx.lifecycle.lifecycleScope
import com.google.android.material.button.MaterialButton
import com.google.android.material.textfield.TextInputEditText
import kotlinx.coroutines.launch
import java.io.IOException

class RegisterActivity : AppCompatActivity() {

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_register)

        val etName = findViewById<TextInputEditText>(R.id.et_name)
        val etEmail = findViewById<TextInputEditText>(R.id.et_email)
        val etPassword = findViewById<TextInputEditText>(R.id.et_password)
        val etConfirmPassword = findViewById<TextInputEditText>(R.id.et_confirm_password)
        val btnRegister = findViewById<MaterialButton>(R.id.btn_register)

        btnRegister.setOnClickListener {
            val name = etName.text.toString().trim()
            val email = etEmail.text.toString().trim()
            val password = etPassword.text.toString().trim()
            val confirmPassword = etConfirmPassword.text.toString().trim()

            if (name.isNotEmpty() && email.isNotEmpty() && password.isNotEmpty() && confirmPassword.isNotEmpty()) {
                if (password == confirmPassword) {
                    // Inicia a chamada de cadastro usando Coroutines
                    lifecycleScope.launch {
                        performRegistration(name, email, password)
                    }
                } else {
                    etConfirmPassword.error = "As senhas não conferem"
                    Toast.makeText(this, "As senhas não conferem", Toast.LENGTH_SHORT).show()
                }
            } else {
                Toast.makeText(this, "Preencha todos os campos", Toast.LENGTH_SHORT).show()
            }
        }
    }

    private suspend fun performRegistration(name: String, email: String, password: String) {
        val request = RegisterRequest(nome = name, email = email, password = password)

        try {
            val response = RetrofitClient.instance.registerUser(request)

            if (response.isSuccessful) {
                // Cadastro bem-sucedido
                Toast.makeText(this, "Cadastro realizado com sucesso!", Toast.LENGTH_LONG).show()

                // Navega de volta para a tela de Login
                val intent = Intent(this, LoginActivity::class.java)
                startActivity(intent)
                finish()
            } else {
                // Erro da API (ex: email já existe)
                val errorBody = response.errorBody()?.string()
                Toast.makeText(this, "Falha no cadastro: ${errorBody ?: "Erro desconhecido"}", Toast.LENGTH_LONG).show()
            }
        } catch (e: IOException) {
            // Erro de rede
            Toast.makeText(this, "Erro de conexão: ${e.message}", Toast.LENGTH_LONG).show()
        }
    }
}
