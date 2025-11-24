package com.pim8.musicplay

import android.os.Bundle
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.Toast
import androidx.fragment.app.Fragment
import androidx.lifecycle.lifecycleScope
import androidx.navigation.fragment.findNavController
import com.pim8.musicplay.databinding.FragmentEditProfileBinding
import kotlinx.coroutines.launch

class EditProfileFragment : Fragment() {

    private var _binding: FragmentEditProfileBinding? = null
    private val binding get() = _binding!!
    private lateinit var sessionManager: SessionManager

    override fun onCreateView(
        inflater: LayoutInflater, container: ViewGroup?,
        savedInstanceState: Bundle?
    ): View {
        _binding = FragmentEditProfileBinding.inflate(inflater, container, false)
        return binding.root
    }

    override fun onViewCreated(view: View, savedInstanceState: Bundle?) {
        super.onViewCreated(view, savedInstanceState)

        sessionManager = SessionManager(requireContext())

        val user = sessionManager.fetchUserData()

        user?.let {
            binding.etName.setText(it.name)
            binding.etEmail.setText(it.email)
        }

        binding.changePasswordButton.setOnClickListener {
            findNavController().navigate(R.id.action_editProfileFragment_to_changePasswordFragment)
        }

        binding.saveProfileButton.setOnClickListener {
            val userToUpdate = sessionManager.fetchUserData()
            val token = sessionManager.fetchAuthToken()

            if (userToUpdate != null && token != null) {
                val newName = binding.etName.text.toString()
                val newEmail = binding.etEmail.text.toString()

                val request = UpdateUserRequest(
                    id = userToUpdate.id,
                    nome = newName,
                    email = newEmail,
                    password = null // Não estamos atualizando a senha aqui
                )

                lifecycleScope.launch {
                    updateUser(token, userToUpdate.id, request)
                }
            }
        }
    }

    private suspend fun updateUser(token: String, id: Int, request: UpdateUserRequest) {
        try {
            val response = RetrofitClient.instance.updateUser("Bearer $token", id, request)

            if (response.isSuccessful) {
                // Sucesso! Atualiza o SessionManager com os dados que acabamos de enviar.
                val updatedUser = User(id = request.id, name = request.nome, email = request.email)
                sessionManager.saveUserData(updatedUser)

                Toast.makeText(requireContext(), "Perfil atualizado com sucesso!", Toast.LENGTH_SHORT).show()
                findNavController().popBackStack() // Volta para a tela de perfil
            } else {
                Toast.makeText(requireContext(), "Falha ao atualizar o perfil", Toast.LENGTH_SHORT).show()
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
