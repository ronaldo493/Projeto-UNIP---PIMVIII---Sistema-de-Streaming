package com.pim8.musicplay

import android.os.Bundle
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.Toast
import androidx.fragment.app.Fragment
import androidx.lifecycle.lifecycleScope
import androidx.navigation.fragment.findNavController
import com.pim8.musicplay.databinding.FragmentChangePasswordBinding
import kotlinx.coroutines.launch

class ChangePasswordFragment : Fragment() {

    private var _binding: FragmentChangePasswordBinding? = null
    private val binding get() = _binding!!
    private lateinit var sessionManager: SessionManager

    override fun onCreateView(
        inflater: LayoutInflater, container: ViewGroup?,
        savedInstanceState: Bundle?
    ): View {
        _binding = FragmentChangePasswordBinding.inflate(inflater, container, false)
        return binding.root
    }

    override fun onViewCreated(view: View, savedInstanceState: Bundle?) {
        super.onViewCreated(view, savedInstanceState)

        sessionManager = SessionManager(requireContext())

        binding.savePasswordButton.setOnClickListener {
            val currentPassword = binding.etCurrentPassword.text.toString()
            val newPassword = binding.etNewPassword.text.toString()
            val confirmNewPassword = binding.etConfirmNewPassword.text.toString()

            if (currentPassword.isEmpty() || newPassword.isEmpty() || confirmNewPassword.isEmpty()) {
                Toast.makeText(requireContext(), "Preencha todos os campos", Toast.LENGTH_SHORT).show()
                return@setOnClickListener
            }

            if (newPassword != confirmNewPassword) {
                Toast.makeText(requireContext(), "As novas senhas não coincidem", Toast.LENGTH_SHORT).show()
                return@setOnClickListener
            }

            val user = sessionManager.fetchUserData()
            val token = sessionManager.fetchAuthToken()

            if (user != null && token != null) {
                lifecycleScope.launch {
                    performPasswordUpdate(user, token, currentPassword, newPassword)
                }
            }
        }
    }

    private suspend fun performPasswordUpdate(user: com.pim8.musicplay.User, token: String, currentPassword: String, newPassword: String) {
        try {
            // 1. Valida a senha atual tentando fazer login
            val loginRequest = LoginRequest(email = user.email, password = currentPassword)
            val loginResponse = RetrofitClient.instance.login(loginRequest)

            if (loginResponse.isSuccessful) {
                // 2. Se a senha atual estiver correta, atualiza para a nova senha
                val updateRequest = UpdateUserRequest(
                    id = user.id,
                    nome = user.name,
                    email = user.email,
                    password = newPassword
                )
                val updateResponse = RetrofitClient.instance.updateUser("Bearer $token", user.id, updateRequest)

                if (updateResponse.isSuccessful) {
                    Toast.makeText(requireContext(), "Senha atualizada com sucesso!", Toast.LENGTH_SHORT).show()
                    findNavController().popBackStack()
                } else {
                    Toast.makeText(requireContext(), "Falha ao atualizar a senha.", Toast.LENGTH_SHORT).show()
                }
            } else {
                // Se o login falhar, a senha atual está incorreta
                Toast.makeText(requireContext(), "A senha atual está incorreta.", Toast.LENGTH_SHORT).show()
            }
        } catch (e: Exception) {
            Toast.makeText(requireContext(), "Erro: ${e.message}", Toast.LENGTH_SHORT).show()
        }
    }

    override fun onDestroyView() {
        super.onDestroyView()
        _binding = null
    }
}
