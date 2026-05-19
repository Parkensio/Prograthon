from flask import Flask, render_template, request, redirect, url_for, flash
import pymysql

app = Flask(__name__)
app.secret_key = "change_this_secret"

# Database configuration — edit if needed
DB_HOST = "195.35.59.3"
DB_PORT = 3306
DB_USER = "u484426513_pac126"
DB_PASS = "?iCHtXey/W2"
DB_NAME = "Laboratorios_g5"


def get_conn():
    return pymysql.connect(
        host=DB_HOST,
        port=DB_PORT,
        user=DB_USER,
        password=DB_PASS,
        database=DB_NAME,
        cursorclass=pymysql.cursors.DictCursor,
        autocommit=True,
    )


@app.route("/")
def index():
    conn = get_conn()
    try:
        with conn.cursor() as cur:
            cur.execute("""
                SELECT r.id_reserva, r.fecha, r.hora_inicio, r.hora_fin, r.estado,
                       u.id_usuario, u.nombre AS usuario_nombre,
                       l.id_laboratorio, l.nombre AS laboratorio_nombre
                FROM reservas_G5 r
                JOIN usuarios_G5 u ON r.id_usuario = u.id_usuario
                JOIN laboratorios_G5 l ON r.id_laboratorio = l.id_laboratorio
                WHERE r.estado = 'activa'
                ORDER BY r.fecha, r.hora_inicio
            """)
            reservas = cur.fetchall()
    finally:
        conn.close()
    return render_template("index.html", reservas=reservas)


@app.route("/reservas/new", methods=["GET", "POST"])
def new_reserva():
    conn = get_conn()
    if request.method == "POST":
        id_usuario = request.form.get("id_usuario")
        id_laboratorio = request.form.get("id_laboratorio")
        fecha = request.form.get("fecha")
        hora_inicio = request.form.get("hora_inicio")
        hora_fin = request.form.get("hora_fin")

        if not (id_usuario and id_laboratorio and fecha and hora_inicio and hora_fin):
            flash("Todos los campos son obligatorios", "danger")
            return redirect(url_for("new_reserva"))

        try:
            with conn.cursor() as cur:
                cur.execute(
                    "INSERT INTO reservas_G5 (id_usuario, id_laboratorio, fecha, hora_inicio, hora_fin) VALUES (%s, %s, %s, %s, %s)",
                    (id_usuario, id_laboratorio, fecha, hora_inicio, hora_fin),
                )
            flash("Reserva creada correctamente", "success")
            return redirect(url_for("index"))
        except Exception as e:
            flash(f"Error al crear la reserva: {e}", "danger")
            return redirect(url_for("new_reserva"))
        finally:
            conn.close()

    # GET: load users and labs
    try:
        with conn.cursor() as cur:
            cur.execute("SELECT id_usuario, nombre FROM usuarios_G5 ORDER BY nombre")
            usuarios = cur.fetchall()
            cur.execute("SELECT id_laboratorio, nombre FROM laboratorios_G5 ORDER BY nombre")
            laboratorios = cur.fetchall()
    finally:
        conn.close()
    return render_template("create_reserva.html", usuarios=usuarios, laboratorios=laboratorios)


@app.route("/reservas/cancel/<int:id_reserva>", methods=["POST"])
def cancel_reserva(id_reserva):
    conn = get_conn()
    try:
        with conn.cursor() as cur:
            cur.execute("UPDATE reservas_G5 SET estado = 'cancelada' WHERE id_reserva = %s", (id_reserva,))
        flash("Reserva cancelada", "info")
    except Exception as e:
        flash(f"Error al cancelar: {e}", "danger")
    finally:
        conn.close()
    return redirect(url_for("index"))


if __name__ == "__main__":
    app.run(host="0.0.0.0", port=5000, debug=True)
