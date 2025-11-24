package com.pim8.musicplay

import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.TextView
import androidx.recyclerview.widget.RecyclerView

class CommentAdapter(private val comments: List<Comment>) : RecyclerView.Adapter<CommentAdapter.ViewHolder>() {

    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): ViewHolder {
        val view = LayoutInflater.from(parent.context).inflate(R.layout.item_comment, parent, false)
        return ViewHolder(view)
    }

    override fun onBindViewHolder(holder: ViewHolder, position: Int) {
        val comment = comments[position]
        holder.userNameTextView.text = comment.nomeUsuario
        holder.commentTextView.text = comment.texto
        holder.dateTextView.text = comment.dataCriacao
    }

    override fun getItemCount() = comments.size

    class ViewHolder(itemView: View) : RecyclerView.ViewHolder(itemView) {
        val userNameTextView: TextView = itemView.findViewById(R.id.user_name_text_view)
        val commentTextView: TextView = itemView.findViewById(R.id.comment_text_view)
        val dateTextView: TextView = itemView.findViewById(R.id.date_text_view)
    }
}
